using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace rvtSetRebarRange.Models
{
    public class RevitModel
    {
        private UIDocument uidoc = null;
        private Document doc = null;

        private string _commandName;

        private readonly Guid _par_DOGMA_VaryingLength = new Guid("ee8d35b0-e2d7-47b3-8b8a-adb31eedac30");//DOGMA_ПеременнаяДлина
        private readonly Guid _par_DOGMA_Position = new Guid("ae8ff999-1f22-4ed7-ad33-61503d85f0f4");//ADSK_Позиция
        private readonly Guid _par_DOGMA_RebarDemA = new Guid("b5ef18b4-453e-49bd-b26c-dfb3bd3ca79c");//DOGMA_АрмА
        private readonly Guid _par_DOGMA_RebarDemB = new Guid("bef64550-0992-4b59-a616-1acaa2e24065");//DOGMA_АрмБ
        private readonly Guid _par_DOGMA_RebarDemC = new Guid("4d1d1719-6bd9-4357-9378-a1d77871e0fd");//DOGMA_АрмВ
        private readonly Guid _par_DOGMA_RebarDemD = new Guid("93ddaf87-08af-4bb9-b48f-87994feec729");//DOGMA_АрмГ
        private readonly Guid _par_DOGMA_RebarDemE = new Guid("ba55593e-d70c-410c-ba60-6e935aa1c169");//DOGMA_АрмД
        private readonly Guid _par_DOGMA_RebarDemL = new Guid("d8841d49-a483-406a-b7c9-c8d3ceaf81b4");//DOGMA_АрмL

        private const string _par_dogma_RangeA_Name = "dogma_АрмАДиапазон";
        private const string _par_dogma_RangeB_Name = "dogma_АрмБДиапазон";
        private const string _par_dogma_RangeC_Name = "dogma_АрмВДиапазон";
        private const string _par_dogma_RangeD_Name = "dogma_АрмГДиапазон";
        private const string _par_dogma_RangeE_Name = "dogma_АрмДДиапазон";
        private const string _par_dogma_RangeL_Name = "dogma_АрмLДиапазон";

        private List<Element> _varyingSetRebars = new List<Element>();
        private List<Element> _varyingLengthRebars = new List<Element>();
        private List<Element> _constantLengthRebars = new List<Element>();


        public RevitModel(UIApplication uiapp, string commandName)
        {
            uidoc = uiapp.ActiveUIDocument;
            doc = uidoc.Document;

            _commandName = commandName;
        }


        private void GetRebars()
        {
            List<Element> rebarElements =
                new FilteredElementCollector(doc)
                .OfCategory(BuiltInCategory.OST_Rebar)
                .Where(el => el is RebarInSystem || el is FamilyInstance || el is Rebar)
                .ToList();

            foreach (Element rebarElement in rebarElements)
            {
                Parameter par_DemA = rebarElement.get_Parameter(_par_DOGMA_RebarDemA);

                if (par_DemA == null)
                {
                    par_DemA = rebarElement.Document.GetElement(rebarElement.GetTypeId()).get_Parameter(_par_DOGMA_RebarDemA);
                }

                if (par_DemA != null)
                {
                    if (rebarElement is Rebar rebar && rebar.DistributionType == DistributionType.VaryingLength)
                    {
                        _varyingSetRebars.Add(rebarElement);
                        continue;
                    }

                    Parameter par_VaryingLength = rebarElement.get_Parameter(_par_DOGMA_VaryingLength);

                    if (par_VaryingLength.HasValue && par_VaryingLength.AsInteger() == 1)
                    {
                        _varyingLengthRebars.Add(rebarElement);
                    }
                    else
                    {
                        _constantLengthRebars.Add(rebarElement);
                    }
                }
            }
        }



        public void SetRebarRenge()
        {
            GetRebars();

            using (Transaction transaction = new Transaction(doc))
            {
                transaction.Start("SetRebarRange");

                foreach (Rebar rebarSet in _varyingSetRebars)
                {
                    SetRangeValue(rebarSet, _par_dogma_RangeA_Name, _par_DOGMA_RebarDemA);
                    SetRangeValue(rebarSet, _par_dogma_RangeB_Name, _par_DOGMA_RebarDemB);
                    SetRangeValue(rebarSet, _par_dogma_RangeC_Name, _par_DOGMA_RebarDemC);
                    SetRangeValue(rebarSet, _par_dogma_RangeD_Name, _par_DOGMA_RebarDemD);
                    SetRangeValue(rebarSet, _par_dogma_RangeE_Name, _par_DOGMA_RebarDemE);
                    SetRangeValue(rebarSet, _par_dogma_RangeL_Name);
                }

                foreach (var positionGroup in _varyingLengthRebars.GroupBy(r => r.get_Parameter(_par_DOGMA_Position).AsValueString()))
                {
                    if (!string.IsNullOrEmpty(positionGroup.Key))
                    {
                        List<Element> rebarSet = positionGroup.ToList();

                        if (rebarSet.Count > 1)
                        {
                            SetRangeValue(rebarSet, _par_dogma_RangeA_Name, _par_DOGMA_RebarDemA);
                            SetRangeValue(rebarSet, _par_dogma_RangeB_Name, _par_DOGMA_RebarDemB);
                            SetRangeValue(rebarSet, _par_dogma_RangeC_Name, _par_DOGMA_RebarDemC);
                            SetRangeValue(rebarSet, _par_dogma_RangeD_Name, _par_DOGMA_RebarDemD);
                            SetRangeValue(rebarSet, _par_dogma_RangeE_Name, _par_DOGMA_RebarDemE);
                            SetRangeValue(rebarSet, _par_dogma_RangeL_Name, _par_DOGMA_RebarDemL, BuiltInParameter.REBAR_ELEM_LENGTH);
                        }
                    }
                }

                foreach (Element rebar in _constantLengthRebars)
                {
                    SetRangeValue(rebar, _par_dogma_RangeA_Name);
                    SetRangeValue(rebar, _par_dogma_RangeB_Name);
                    SetRangeValue(rebar, _par_dogma_RangeC_Name);
                    SetRangeValue(rebar, _par_dogma_RangeD_Name);
                    SetRangeValue(rebar, _par_dogma_RangeE_Name);
                    SetRangeValue(rebar, _par_dogma_RangeL_Name);
                }

                transaction.Commit();
            }
        }


        public void SetRangeValue(Rebar rebarSet, string parameterName, Guid parameterGuid)
        {
            ElementId parameterId = rebarSet.get_Parameter(parameterGuid)?.Id;

            if (parameterId != null)
            {
                List<double> values = new List<double>();

                for (int i = 0; i < rebarSet.NumberOfBarPositions; i++)
                {
                    DoubleParameterValue parameterValue = rebarSet?.GetParameterValueAtIndex(parameterId, i) as DoubleParameterValue;

                    if (parameterValue != null)
                    {
                        values.Add(parameterValue.Value);
                    }
                }

                if (values.Any())
                {
                    double minValue = Math.Round(values.Min() * 304.8 / 5) * 5;
                    double maxValue = Math.Round(values.Max() * 304.8 / 5) * 5;

                    if (minValue < maxValue)
                    {
                        rebarSet.LookupParameter(parameterName)?.Set(minValue + "..." + maxValue);
                        return;
                    }
                }

            }

            rebarSet.LookupParameter(parameterName)?.Set(string.Empty);
        }


        public void SetRangeValue(Rebar rebarSet, string parameterName)
        {
            ElementId parameterId = new ElementId(-1017016);

            List<double> values = new List<double>();

            for (int i = 0; i < rebarSet.NumberOfBarPositions; i++)
            {
                DoubleParameterValue parameterValue = rebarSet?.GetParameterValueAtIndex(parameterId, i) as DoubleParameterValue;

                if (parameterValue != null)
                {
                    values.Add(parameterValue.Value);
                }
            }

            if (values.Any())
            {
                double minValue = Math.Round(values.Min() * 304.8 / 5) * 5;
                double maxValue = Math.Round(values.Max() * 304.8 / 5) * 5;

                if (minValue < maxValue)
                {
                    rebarSet.LookupParameter(parameterName)?.Set(minValue + "..." + maxValue);
                    return;
                }
            }
            rebarSet.LookupParameter(parameterName)?.Set(string.Empty);
        }


        public void SetRangeValue(List<Element> elements, string parameterName, Guid parameterGuid)
        {
            if (elements.First().get_Parameter(parameterGuid) != null)
            {
                List<double> values = elements.Select(r => r.get_Parameter(parameterGuid).AsDouble()).ToList();

                if (values.Any())
                {
                    double minValue = Math.Round(values.Min() * 304.8 / 5) * 5;
                    double maxValue = Math.Round(values.Max() * 304.8 / 5) * 5;

                    if (minValue < maxValue)
                    {
                        elements.ForEach(r => r.LookupParameter(parameterName)?.Set(minValue + "..." + maxValue));
                        return;
                    }
                }
            }
            elements.ForEach(r => r.LookupParameter(parameterName)?.Set(string.Empty));
        }


        public void SetRangeValue(List<Element> elements, string parameterName, Guid parameterGuid, BuiltInParameter builtInParameter)
        {
            List<double> values = new List<double>();

            foreach (Element element in elements)
            {
                Parameter parameter = element.get_Parameter(parameterGuid);
                if (parameter == null)
                {
                    parameter = element.get_Parameter(builtInParameter);
                }
                if (parameter != null)
                {
                    values.Add(parameter.AsDouble());
                }
            }

            if (values.Any())
            {
                double minValue = Math.Round(values.Min() * 304.8 / 5) * 5;
                double maxValue = Math.Round(values.Max() * 304.8 / 5) * 5;

                if (minValue < maxValue)
                {
                    elements.ForEach(r => r.LookupParameter(parameterName)?.Set(minValue + "..." + maxValue));
                    return;
                }
            }
            elements.ForEach(r => r.LookupParameter(parameterName)?.Set(string.Empty));
        }


        public void SetRangeValue(Element element, string parameterName)
        {
            Parameter parameter = element.LookupParameter(parameterName);
            if (parameter != null && parameter.HasValue)
            {
                parameter?.Set(string.Empty);
            }
        }
    }
}


using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace PryTienda.BusinessLogicLayer.Models
{
    // Lo que ENVÍAS en el body del POST /units/batch
    public class UnitBatch
    {
        [JsonProperty("EMPRESA")]
        public string Company { get; set; }

        [JsonProperty("BASE")]
        public string Base { get; set; }

        [JsonProperty("TIPO")]
        public string Type { get; set; }

        [JsonProperty("DIVISION")]
        public string Divission { get; set; }

        [JsonProperty("No. ECONOMICO (ID)")]
        public string EconomicNumber { get; set; }

        [JsonProperty("MARCA")]
        public string Brand { get; set; }

        [JsonProperty("MODELO")]
        public string Model { get; set; }

        [JsonProperty("AÑO")]
        public int Year { get; set; }

        [JsonProperty("No. SERIE")]
        public string SerialNumber { get; set; }

        [JsonProperty("ESTATUS")]
        public string Status { get; set; }
    }

    // Lo que REGRESA la API cuando envías un batch
    public class UnitBatchApiResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public List<UnitBatchResponseItem> Data { get; set; }

        [JsonProperty("error")]
        public object Error { get; set; }

        [JsonProperty("inserted")]
        public int Inserted { get; set; }

        [JsonProperty("noInserted")]
        public int NoInserted { get; set; }

        [JsonProperty("total")]
        public int Total { get; set; }
    }

    // Cada elemento dentro de "data"
    public class UnitBatchResponseItem
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("typeActId")]
        public int TypeActId { get; set; }

        [JsonProperty("companyId")]
        public int CompanyId { get; set; }

        [JsonProperty("divissionId")]
        public int? DivissionId { get; set; }

        [JsonProperty("economicNumber")]
        public string EconomicNumber { get; set; }

        [JsonProperty("brandId")]
        public int BrandId { get; set; }

        [JsonProperty("modelId")]
        public int? ModelId { get; set; }

        [JsonProperty("unitStatusId")]
        public int UnitStatusId { get; set; }

        [JsonProperty("year")]
        public int Year { get; set; }

        [JsonProperty("serie")]
        public string Serie { get; set; }

        [JsonProperty("base")]
        public string Base { get; set; }

        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updatedAt")]
        public DateTime UpdatedAt { get; set; }

        [JsonProperty("company")]
        public RelatedEntity Company { get; set; }

        [JsonProperty("typeAct")]
        public RelatedEntity TypeAct { get; set; }

        [JsonProperty("brand")]
        public RelatedEntity Brand { get; set; }

        [JsonProperty("model")]
        public RelatedEntity Model { get; set; }

        [JsonProperty("divission")]
        public RelatedEntity Divission { get; set; }

        [JsonProperty("unitStatus")]
        public RelatedEntity UnitStatus { get; set; }
    }

    // Entidades relacionadas (company, brand, model, etc.)
    public class RelatedEntity
    {
        [JsonProperty("id")]
        public int? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}

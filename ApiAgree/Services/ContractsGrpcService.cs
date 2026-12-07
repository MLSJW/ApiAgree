using ApiAgree.Grpc;
using Grpc.Core;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;



namespace ApiAgree.Services
{
    public class ContractsGrpcService : Contracts.ContractsBase
    {
        public override Task<ContractResponse> CreateContract(CreateContractRequest request, ServerCallContext context) { }

        public override Task<GetContractsResponse> GetContracts(GetContractsRequest request, ServerCallContext context) { }
    }
}

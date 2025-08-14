using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RhinoComputeMCP.Services
{
    public interface IComputeService
    {
        Task<string> GetVersionAsync();
    }
}
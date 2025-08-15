using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Rhino.Geometry;

namespace RhinoComputeMCP.Services
{
    public interface IComputeService
    {
        Task<string> GetVersionAsync();

        Mesh CreateFromBrep(Brep b);
    }
}
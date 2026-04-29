using Server.Registry.API.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Server.Registry.API.Public {
	public interface IRunConfigurationService {
		Task<RunConfigurationDTO> GetRunConfiguration(CancellationToken cancellationToken = default);
	}
}

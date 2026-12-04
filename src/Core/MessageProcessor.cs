#region Copyright notice and license

// Copyright 2023-2026 ScaleOut Software, Inc.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

#endregion

using System;
using System.Threading.Tasks;

namespace Scaleout.Modules.DigitalTwin.Abstractions
{
	/// <summary>
	/// Abstract base class that must be subclassed to implement the message processor which
	/// processes incoming messages for a digital twin object.
	/// </summary>
	/// <typeparam name="TDigitalTwin">User-defined type for a digital twin object.</typeparam>
	public abstract class MessageProcessor<TDigitalTwin> : MessageProcessor where TDigitalTwin: DigitalTwinBase<TDigitalTwin>
    {
        /// <summary>
        /// This method is called by ScaleOut StreamServer to pass new messages
        /// to the specified digital twin object.
        /// </summary>
        /// <param name="context">The digital twin message processing context.</param>
        /// <param name="digitalTwin">The target digital twin object.</param>
        /// <param name="msgBytes">Message data to be processed.</param>
        /// <returns><see cref="ProcessingResult.DoUpdate"/> when the digital twin
        /// object and the list of processed messages need to be updated and <see cref="ProcessingResult.NoUpdate"/> when
        /// no updates are needed.</returns>
        public abstract Task<ProcessingResult> ProcessMessageAsync(ProcessingContext<TDigitalTwin> context, TDigitalTwin digitalTwin, byte[] msgBytes);

        /// <summary>
        /// Processes a command and returns whether to update the associated digital twin instance.
        /// </summary>
        /// <param name="context">The digital twin processing context.</param>
        /// <param name="digitalTwin">The target digital twin object.</param>
        /// <param name="commandName">The name of the command to be processed.</param>
        /// <param name="commandJsonBytes">The command data to be processed (a JSON object serialized as a utf-8 encoded byte array).</param>
        /// <returns><see cref="ProcessingResult.DoUpdate"/> when the digital twin
        /// object and the list of processed commands need to be updated and <see cref="ProcessingResult.NoUpdate"/> when
        /// no updates are needed.</returns>
        /// <exception cref="NotSupportedException"></exception>
        public virtual Task<ProcessingResult> ProcessCommandAsync(ProcessingContext<TDigitalTwin> context, TDigitalTwin digitalTwin, string commandName, byte[] commandJsonBytes)
        {
            throw new NotSupportedException($"The MessageProcessor for '{digitalTwin?.Model}' does not support commands. To support commands, override the ProcessCommandAsync method in the MessageProcessor implementation.");
        }

		/// <inheritdoc/>
		internal override Type DigitalTwinModelType { get => typeof(TDigitalTwin); }

	}

	/// <summary>
	/// The top level abstract base class used by ScaleOut Digital Twin Library.
	/// </summary>
	public abstract class MessageProcessor
	{
		/// <summary>
		/// Gets the user-defined type for a digital twin model associated with this
		/// MessageProcessor.
		/// </summary>
		internal abstract Type DigitalTwinModelType { get; }

	}
}

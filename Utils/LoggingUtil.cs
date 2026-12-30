using Il2CppInterop.Runtime.Injection;
using System;

namespace SPTOpenSesame.Utils
{
    internal class LoggingUtil : Il2CppSystem.Object
    {
        private BepInEx.Logging.ManualLogSource _logger = null!;

        public LoggingUtil(IntPtr pointer) : base(pointer)
        {

        }

        public LoggingUtil(BepInEx.Logging.ManualLogSource logger) : base(ClassInjector.DerivedConstructorPointer<LoggingUtil>())
        {
            ClassInjector.DerivedConstructorBody(this);
            ClassInjector.InvokeBaseConstructor<Il2CppSystem.Object>(this);

            _logger = logger;
        }

        public void LogDebug(string message)
        {
            _logger.LogDebug(message);
        }

        public void LogInfo(string message)
        {
            _logger.LogInfo(message);
        }

        public void LogWarning(string message)
        {
            _logger.LogWarning(message);
        }

        public void LogError(string message)
        {
            _logger.LogError(message);
        }
    }
}
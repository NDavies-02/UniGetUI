using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Microsoft.UI.Xaml.Controls;
using UniGetUI.PackageEngine.Interfaces;
using UniGetUI.PackageEngine.PackageClasses;

namespace UniGetUI.Interface.Widgets
{
    public partial class PackageItemContainer : ItemContainer
    {
        public IPackage? Package { get; set; }
        public PackageWrapper Wrapper { get; set; } = null!;

        protected override AutomationPeer OnCreateAutomationPeer() =>
            new PackageItemContainerAutomationPeer(this);
    }

    internal sealed class PackageItemContainerAutomationPeer
        : FrameworkElementAutomationPeer,
            IToggleProvider
    {
        private readonly PackageItemContainer _owner;

        public PackageItemContainerAutomationPeer(PackageItemContainer owner)
            : base(owner) => _owner = owner;

        public Microsoft.UI.Xaml.Automation.Provider.ToggleState ToggleState =>
            _owner.Wrapper?.IsChecked == true
                ? Microsoft.UI.Xaml.Automation.Provider.ToggleState.On
                : Microsoft.UI.Xaml.Automation.Provider.ToggleState.Off;

        public void Toggle()
        {
            if (_owner.Wrapper is not { } wrapper)
                return;

            var oldState = ToggleState;
            wrapper.IsChecked = !wrapper.IsChecked;
            RaisePropertyChangedEvent(
                TogglePatternIdentifiers.ToggleStateProperty,
                oldState,
                ToggleState
            );
        }

        protected override object? GetPatternCore(PatternInterface patternInterface) =>
            patternInterface == PatternInterface.Toggle
                ? this
                : base.GetPatternCore(patternInterface);

        protected override AutomationControlType GetAutomationControlTypeCore() =>
            AutomationControlType.CheckBox;
    }
}

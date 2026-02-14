namespace Project1.Components
{
    internal class SuccessComponentState
    {
    }

    internal partial class SuccessComponent : Component<SuccessComponentState>
    {
        public override VisualNode Render()
            => Border(
                    VStack(
                        Label("All set")
                            .FontSize(18)
                            .TextColor(Colors.White),

                        Label("Everything looks good")
                            .FontSize(14)
                            .TextColor(Colors.White)
                    )
                    .Spacing(4)
                    .Padding(16)
                )
                .BackgroundColor(Colors.SeaGreen);
    }
}

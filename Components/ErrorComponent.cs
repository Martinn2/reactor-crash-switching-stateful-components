namespace Project1.Components
{
    internal class ErrorComponentState
    {
    }

    internal partial class ErrorComponent : Component<ErrorComponentState>
    {
        public override VisualNode Render()
            => Border(
                    VStack(
                        Label("Something went wrong")
                            .FontSize(18)
                            .TextColor(Colors.White),

                        Label("Please try again")
                            .FontSize(14)
                            .TextColor(Colors.White)
                    )
                    .Spacing(4)
                    .Padding(16)
                )
                .BackgroundColor(Colors.IndianRed);
    }
}

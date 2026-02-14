using System;

namespace Project1.Components
{
    internal class HomePageState
    {
        public int Counter { get; set; }
        public bool IsError { get; set; }
    }

    partial class HomePage : Component<HomePageState>
    {
        public override VisualNode Render()
        {
            return ContentPage(
                ScrollView(
                    VStack(
                        HStack(
                            CheckBox()
                                .IsChecked(State.IsError)
                                .OnCheckedChanged(e => SetState(s => s.IsError = e.Value)),
                            Label("Show error")
                                .VCenter()
                        )
                        .Spacing(8)
                        .HCenter(),

                        State.IsError ? new ErrorComponent() : new SuccessComponent()
                    )
                    .VCenter()
                    .Spacing(25)
                    .Padding(30, 0)
                )
            );
        }
    }
}

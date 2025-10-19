using System;
using System.Collections.Generic;

namespace Practice7
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }

    public class Light
    {
        private readonly string _location;
        public Light(string location) => _location = location;
        public void On() => Console.WriteLine($"{_location} light ON");
        public void Off() => Console.WriteLine($"{_location} light OFF");
    }

    public class Television
    {
        private readonly string _location;
        public Television(string location) => _location = location;
        public void On() => Console.WriteLine($"{_location} TV ON");
        public void Off() => Console.WriteLine($"{_location} TV OFF");
    }

    public class AirConditioner
    {
        private readonly string _location;
        private int _temp = 24;
        public AirConditioner(string location) => _location = location;
        public void On() => Console.WriteLine($"{_location} AC ON at {_temp}°C");
        public void Off() => Console.WriteLine($"{_location} AC OFF");
        public void SetTemperature(int temp)
        {
            _temp = temp;
            Console.WriteLine($"{_location} temperature set to {_temp}°C");
        }
    }

    public class LightOnCommand : ICommand
    {
        private Light _light;
        public LightOnCommand(Light light) => _light = light;
        public void Execute() => _light.On();
        public void Undo() => _light.Off();
    }

    public class LightOffCommand : ICommand
    {
        private Light _light;
        public LightOffCommand(Light light) => _light = light;
        public void Execute() => _light.Off();
        public void Undo() => _light.On();
    }

    public class TVOnCommand : ICommand
    {
        private Television _tv;
        public TVOnCommand(Television tv) => _tv = tv;
        public void Execute() => _tv.On();
        public void Undo() => _tv.Off();
    }

    public class TVOffCommand : ICommand
    {
        private Television _tv;
        public TVOffCommand(Television tv) => _tv = tv;
        public void Execute() => _tv.Off();
        public void Undo() => _tv.On();
    }

    public class ACOnCommand : ICommand
    {
        private AirConditioner _ac;
        public ACOnCommand(AirConditioner ac) => _ac = ac;
        public void Execute() => _ac.On();
        public void Undo() => _ac.Off();
    }

    public class ACOffCommand : ICommand
    {
        private AirConditioner _ac;
        public ACOffCommand(AirConditioner ac) => _ac = ac;
        public void Execute() => _ac.Off();
        public void Undo() => _ac.On();
    }

    public class MacroCommand : ICommand
    {
        private List<ICommand> _commands;
        public MacroCommand(List<ICommand> commands) => _commands = commands;
        public void Execute() { foreach (var c in _commands) c.Execute(); }
        public void Undo() { foreach (var c in _commands) c.Undo(); }
    }

    public class RemoteControl
    {
        private Dictionary<int, ICommand> _slots = new();
        private Stack<ICommand> _undoStack = new();
        private Stack<ICommand> _redoStack = new();

        public void SetCommand(int slot, ICommand command) => _slots[slot] = command;
        public void PressButton(int slot)
        {
            if (_slots.ContainsKey(slot))
            {
                _slots[slot].Execute();
                _undoStack.Push(_slots[slot]);
            }
            else Console.WriteLine("No command assigned to this slot");
        }
        public void Undo()
        {
            if (_undoStack.Count > 0)
            {
                var cmd = _undoStack.Pop();
                cmd.Undo();
                _redoStack.Push(cmd);
            }
            else Console.WriteLine("Nothing to undo");
        }
        public void Redo()
        {
            if (_redoStack.Count > 0)
            {
                var cmd = _redoStack.Pop();
                cmd.Execute();
                _undoStack.Push(cmd);
            }
            else Console.WriteLine("Nothing to redo");
        }
    }

    public abstract class ReportGenerator
    {
        public void GenerateReport()
        {
            LoadData();
            FormatData();
            CreateFile();
            if (CustomerWantsSave())
                SaveReport();
        }

        protected abstract void LoadData();
        protected abstract void FormatData();
        protected abstract void CreateFile();
        protected virtual bool CustomerWantsSave() => true;
        protected virtual void SaveReport() => Console.WriteLine("Report saved");
    }

    public class PdfReport : ReportGenerator
    {
        protected override void LoadData() => Console.WriteLine("Loading data for PDF");
        protected override void FormatData() => Console.WriteLine("Formatting data for PDF");
        protected override void CreateFile() => Console.WriteLine("Creating PDF report");
    }

    public class ExcelReport : ReportGenerator
    {
        protected override void LoadData() => Console.WriteLine("Loading data for Excel");
        protected override void FormatData() => Console.WriteLine("Formatting data for Excel");
        protected override void CreateFile() => Console.WriteLine("Creating Excel file");
        protected override void SaveReport() => Console.WriteLine("Excel report saved successfully");
    }

    public class HtmlReport : ReportGenerator
    {
        protected override void LoadData() => Console.WriteLine("Loading data for HTML");
        protected override void FormatData() => Console.WriteLine("Formatting data for HTML");
        protected override void CreateFile() => Console.WriteLine("Generating HTML page");
    }

    public interface IMediator
    {
        void SendMessage(string message, IUser user, string channel);
        void AddUser(IUser user, string channel);
        void RemoveUser(IUser user, string channel);
    }

    public interface IUser
    {
        void Receive(string message);
        void Send(string message, string channel);
        string Name { get; }
    }

    public class ChannelMediator : IMediator
    {
        private Dictionary<string, List<IUser>> _channels = new();

        public void AddUser(IUser user, string channel)
        {
            if (!_channels.ContainsKey(channel))
                _channels[channel] = new List<IUser>();
            _channels[channel].Add(user);
            Console.WriteLine($"{user.Name} joined {channel}");
        }

        public void RemoveUser(IUser user, string channel)
        {
            if (_channels.ContainsKey(channel))
            {
                _channels[channel].Remove(user);
                Console.WriteLine($"{user.Name} left {channel}");
            }
        }

        public void SendMessage(string message, IUser sender, string channel)
        {
            if (!_channels.ContainsKey(channel))
            {
                Console.WriteLine($"Channel {channel} not found");
                return;
            }

            foreach (var user in _channels[channel])
            {
                if (user != sender)
                    user.Receive($"{sender.Name} in {channel}: {message}");
            }
        }
    }

    public class ChatUser : IUser
    {
        private IMediator _mediator;
        public string Name { get; private set; }
        public ChatUser(IMediator mediator, string name)
        {
            _mediator = mediator;
            Name = name;
        }

        public void Send(string message, string channel)
        {
            Console.WriteLine($"{Name} sends message to {channel}: {message}");
            _mediator.SendMessage(message, this, channel);
        }

        public void Receive(string message) => Console.WriteLine(message);
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Command Pattern Demo:");
            var livingLight = new Light("Living Room");
            var tv = new Television("Bedroom");
            var ac = new AirConditioner("Living Room");

            var remote = new RemoteControl();
            remote.SetCommand(1, new LightOnCommand(livingLight));
            remote.SetCommand(2, new TVOnCommand(tv));
            remote.SetCommand(3, new ACOnCommand(ac));

            remote.PressButton(1);
            remote.PressButton(2);
            remote.Undo();
            remote.Redo();

            var macro = new MacroCommand(new List<ICommand> {
                new LightOffCommand(livingLight),
                new TVOffCommand(tv),
                new ACOffCommand(ac)
            });
            remote.SetCommand(4, macro);
            remote.PressButton(4);
            remote.Undo();

            Console.WriteLine("\nTemplate Method Pattern Demo:");
            ReportGenerator pdf = new PdfReport();
            pdf.GenerateReport();
            ReportGenerator excel = new ExcelReport();
            excel.GenerateReport();
            ReportGenerator html = new HtmlReport();
            html.GenerateReport();

            Console.WriteLine("\nMediator Pattern Demo:");
            var mediator = new ChannelMediator();
            var user1 = new ChatUser(mediator, "Alice");
            var user2 = new ChatUser(mediator, "Bob");
            var user3 = new ChatUser(mediator, "Charlie");

            mediator.AddUser(user1, "general");
            mediator.AddUser(user2, "general");
            mediator.AddUser(user3, "games");

            user1.Send("Hello everyone!", "general");
            user3.Send("Anyone here?", "games");
        }
    }
}


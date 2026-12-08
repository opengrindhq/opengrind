import java.util.ArrayDeque;
import java.util.Deque;

/** Runs commands on the canvas and keeps what can be undone and what can be redone. */
class History {
    private final Canvas canvas;
    private final Deque<Command> done = new ArrayDeque<>();
    private final Deque<Command> undone = new ArrayDeque<>();

    History(Canvas canvas) {
        this.canvas = canvas;
    }

    void run(Command command) {
        command.apply(canvas);
        done.push(command);
        undone.clear();
    }

    boolean undo() {
        if (done.isEmpty()) {
            return false;
        }
        Command command = done.pop();
        command.revert(canvas);
        undone.push(command);
        return true;
    }

    boolean redo() {
        if (undone.isEmpty()) {
            return false;
        }
        Command command = undone.pop();
        command.apply(canvas);
        done.push(command);
        return true;
    }
}

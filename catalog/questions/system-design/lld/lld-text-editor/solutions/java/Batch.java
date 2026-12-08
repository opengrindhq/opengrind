import java.util.List;

/** Several commands that count as one: applied in order, undone in reverse. */
class Batch implements Command {
    private final List<Command> parts;

    Batch(List<Command> parts) {
        this.parts = parts;
    }

    @Override
    public void apply(Document doc) {
        for (Command part : parts) {
            part.apply(doc);
        }
    }

    @Override
    public void undo(Document doc) {
        for (int i = parts.size() - 1; i >= 0; i--) {
            parts.get(i).undo(doc);
        }
    }
}

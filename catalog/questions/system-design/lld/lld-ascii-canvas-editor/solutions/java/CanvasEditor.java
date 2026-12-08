import java.util.List;

/** The class the tests call. It only passes calls along to the editor. */
class CanvasEditor {
    private final Editor editor;

    public CanvasEditor(int width, int height) {
        editor = new Editor(width, height);
    }

    public int addBox(int x, int y, int w, int h) {
        return editor.add(Box.of(x, y, w, h));
    }

    public int addLine(int x1, int y1, int x2, int y2) {
        return editor.add(Line.of(x1, y1, x2, y2));
    }

    public int addText(int x, int y, String text) {
        return editor.add(Text.of(x, y, text));
    }

    public List<String> render() {
        return editor.render();
    }

    public boolean undo() {
        return editor.undo();
    }

    public boolean redo() {
        return editor.redo();
    }

    public int select(int x, int y) {
        return editor.select(x, y);
    }

    public boolean move(int shape, int dx, int dy) {
        return editor.move(shape, dx, dy);
    }

    public boolean removeShape(int shape) {
        return editor.remove(shape);
    }
}

import java.util.List;

/** Turns each request into a command, and answers with the sentinel the request calls for. */
class Editor {
    private final Canvas canvas;
    private final History history;

    Editor(int width, int height) {
        canvas = new Canvas(width, height);
        history = new History(canvas);
    }

    int add(Shape shape) {
        if (shape == null) {
            return -1;
        }
        int id = canvas.newId();
        history.run(new AddShape(id, shape));
        return id;
    }

    List<String> render() {
        return canvas.render();
    }

    boolean undo() {
        return history.undo();
    }

    boolean redo() {
        return history.redo();
    }

    int select(int x, int y) {
        return canvas.hit(x, y);
    }

    boolean move(int shapeId, int dx, int dy) {
        if (canvas.get(shapeId) == null || (dx == 0 && dy == 0)) {
            return false;
        }
        history.run(new MoveShape(shapeId, dx, dy));
        return true;
    }

    boolean remove(int shapeId) {
        Shape shape = canvas.get(shapeId);
        if (shape == null) {
            return false;
        }
        history.run(new RemoveShape(shapeId, shape));
        return true;
    }
}

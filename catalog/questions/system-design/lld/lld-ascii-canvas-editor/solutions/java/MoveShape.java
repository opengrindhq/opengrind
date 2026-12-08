/** Shifts a shape, and shifts it back by the opposite amounts to revert. */
class MoveShape implements Command {
    private final int shapeId;
    private final int dx;
    private final int dy;

    MoveShape(int shapeId, int dx, int dy) {
        this.shapeId = shapeId;
        this.dx = dx;
        this.dy = dy;
    }

    @Override
    public void apply(Canvas canvas) {
        shift(canvas, dx, dy);
    }

    @Override
    public void revert(Canvas canvas) {
        shift(canvas, -dx, -dy);
    }

    private void shift(Canvas canvas, int byX, int byY) {
        canvas.put(shapeId, canvas.get(shapeId).moved(byX, byY));
    }
}

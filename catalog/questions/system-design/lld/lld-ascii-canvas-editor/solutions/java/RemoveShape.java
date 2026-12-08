/** Takes a shape out of the drawing, and puts it back under the same id to revert. */
class RemoveShape implements Command {
    private final int shapeId;
    private final Shape shape;

    RemoveShape(int shapeId, Shape shape) {
        this.shapeId = shapeId;
        this.shape = shape;
    }

    @Override
    public void apply(Canvas canvas) {
        canvas.take(shapeId);
    }

    @Override
    public void revert(Canvas canvas) {
        canvas.put(shapeId, shape);
    }
}

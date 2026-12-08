/** Puts a shape in the drawing under its id, and takes it out again to revert. */
class AddShape implements Command {
    private final int shapeId;
    private final Shape shape;

    AddShape(int shapeId, Shape shape) {
        this.shapeId = shapeId;
        this.shape = shape;
    }

    @Override
    public void apply(Canvas canvas) {
        canvas.put(shapeId, shape);
    }

    @Override
    public void revert(Canvas canvas) {
        canvas.take(shapeId);
    }
}

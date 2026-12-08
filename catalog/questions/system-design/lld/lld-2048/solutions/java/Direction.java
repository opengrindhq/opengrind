import java.util.List;

/** One of the four ways to slide. It maps a line number and a place along the line to a cell. */
class Direction {
    static final List<Direction> ALL = List.of(
            new Direction("left"), new Direction("right"), new Direction("up"), new Direction("down"));

    final String name;

    Direction(String name) {
        this.name = name;
    }

    /** The direction with this name, or null. */
    static Direction parse(String name) {
        for (Direction direction : ALL) {
            if (direction.name.equals(name)) {
                return direction;
            }
        }
        return null;
    }

    /** The cell {row, col} at place pos of a line, where place 0 is the edge the tiles slide toward. */
    int[] at(int size, int line, int pos) {
        switch (name) {
            case "left":
                return new int[] {line, pos};
            case "right":
                return new int[] {line, size - 1 - pos};
            case "up":
                return new int[] {pos, line};
            default:
                return new int[] {size - 1 - pos, line};
        }
    }
}

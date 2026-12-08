import java.util.List;

interface Shape {
    /** Every cell this shape draws, with its character. */
    List<Cell> cells();

    /** Whether a click at this cell hits the shape. */
    boolean covers(int x, int y);

    /** The same shape, shifted. */
    Shape moved(int dx, int dy);
}

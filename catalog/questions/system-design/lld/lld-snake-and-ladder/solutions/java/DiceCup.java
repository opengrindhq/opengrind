import java.util.List;

/** Some dice with the same number of faces; a roll moves by the total of their faces. */
class DiceCup implements Die {
    private final int count;
    private final int faces;

    DiceCup(int count, int faces) {
        this.count = count;
        this.faces = faces;
    }

    static boolean fits(int count, int faces) {
        return count >= 1 && count <= 4 && faces >= 2 && faces <= 12;
    }

    @Override
    public int steps(List<Integer> values) {
        if (values.size() != count) {
            return -1;
        }
        int total = 0;
        for (int value : values) {
            if (value < 1 || value > faces) {
                return -1;
            }
            total += value;
        }
        return total;
    }
}

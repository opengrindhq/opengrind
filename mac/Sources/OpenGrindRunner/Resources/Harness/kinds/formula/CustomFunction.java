/** A hidden formula, increasing in x and in y; the harness picks it by id. */
class CustomFunction {
    private final int id;

    CustomFunction(int id) {
        if (id < 1 || id > 9) throw new IllegalArgumentException("there is no formula " + id);
        this.id = id;
    }

    public int f(int x, int y) {
        long a = x, b = y, v;
        switch (id) {
            case 1: v = a + b; break;
            case 2: v = a * b; break;
            case 3: v = a * a + b; break;
            case 4: v = a + b * b; break;
            case 5: v = a * a + b * b; break;
            case 6: v = a * b + a + b; break;
            case 7: v = 2 * a + 3 * b; break;
            case 8: v = a * a * a + b; break;
            default: v = a + b * b * b;
        }
        // Past int, held at the edge so the formula still never decreases.
        return (int) Math.max(Integer.MIN_VALUE, Math.min(Integer.MAX_VALUE, v));
    }
}

/** The ships at hidden points; hasShips asks about a rectangle (edges included). The harness may limit the calls. */
class Sea {
    private final int[][] ships;
    private final long limit;
    private long calls;
    // The first call past the limit: it fails the test even if the code catches it.
    private RuntimeException overrun;

    private void count(String name) {
        if (limit >= 0 && ++calls > limit) {
            RuntimeException e = new IllegalStateException("called " + name + " more than " + limit + " times");
            if (overrun == null) overrun = e;
            throw e;
        }
    }

    Sea(int[][] ships, long limit) {
        this.ships = ships;
        this.limit = limit;
    }

    public boolean hasShips(int[] topRight, int[] bottomLeft) {
        count("hasShips");
        if (topRight[0] < bottomLeft[0] || topRight[1] < bottomLeft[1]) throw new IllegalArgumentException("hasShips needs topRight to be above and to the right of bottomLeft");
        for (int[] ship : ships) {
            if (bottomLeft[0] <= ship[0] && ship[0] <= topRight[0] && bottomLeft[1] <= ship[1] && ship[1] <= topRight[1]) return true;
        }
        return false;
    }
}

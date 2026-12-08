class Robot {
    private final int w, h, loop;
    private int s = 0;  // steps taken around the border; 0 is the start cell
    private boolean moved = false;

    public Robot(int width, int height) {
        this.w = width;
        this.h = height;
        this.loop = 2 * (width + height) - 4;  // the number of border cells
    }

    public void step(int num) {
        s = (s + num) % loop;
        moved = true;
    }

    public int[] getPos() {
        if (s == 0) return new int[]{0, 0};
        if (s <= w - 1) return new int[]{s, 0};
        if (s <= w + h - 2) return new int[]{w - 1, s - (w - 1)};
        if (s <= 2 * w + h - 3) return new int[]{w - 1 - (s - (w + h - 2)), h - 1};
        return new int[]{0, h - 1 - (s - (2 * w + h - 3))};
    }

    public String getDir() {
        if (s == 0) return moved ? "South" : "East";
        if (s <= w - 1) return "East";
        if (s <= w + h - 2) return "North";
        if (s <= 2 * w + h - 3) return "West";
        return "South";
    }
}

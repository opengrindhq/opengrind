class Robot {
    private final int right, top, loop;
    private final int corner1, corner2, corner3;  // the step count at three of the corners, in walking order
    private int s = 0;  // steps taken around the border; 0 is the start cell
    private boolean moved = false;

    public Robot(int width, int height) {
        right = width - 1;
        top = height - 1;
        loop = 2 * (width + height) - 4;  // the number of border cells
        corner1 = right;
        corner2 = corner1 + top;
        corner3 = corner2 + right;
    }

    public void step(int num) {
        int total = s + num;
        s = total % loop;
        moved = true;
    }

    public int[] getPos() {
        if (s == 0) return new int[]{0, 0};
        if (s <= corner1) return new int[]{s, 0};
        if (s <= corner2) {
            int past = s - corner1;
            return new int[]{right, past};
        }
        if (s <= corner3) {
            int past = s - corner2;
            return new int[]{right - past, top};
        }
        int past = s - corner3;
        return new int[]{0, top - past};
    }

    public String getDir() {
        if (s == 0) return moved ? "South" : "East";
        if (s <= corner1) return "East";
        if (s <= corner2) return "North";
        if (s <= corner3) return "West";
        return "South";
    }
}

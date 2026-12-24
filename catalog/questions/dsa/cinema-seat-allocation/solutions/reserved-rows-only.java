class Solution {
    private static final int LEFT = (1 << 2) | (1 << 3) | (1 << 4) | (1 << 5);
    private static final int MIDDLE = (1 << 4) | (1 << 5) | (1 << 6) | (1 << 7);
    private static final int RIGHT = (1 << 6) | (1 << 7) | (1 << 8) | (1 << 9);

    public int maxNumberOfFamilies(int n, int[][] reservedSeats) {
        Map<Integer, Integer> taken = new HashMap<>();
        for (int[] reserved : reservedSeats) {
            taken.merge(reserved[0], 1 << reserved[1], (a, b) -> a | b);
        }
        int emptyRows = n - taken.size();
        int total = 2 * emptyRows; // every row nobody touched seats two groups
        for (int seats : taken.values()) {
            boolean leftFree = (seats & LEFT) == 0;
            boolean middleFree = (seats & MIDDLE) == 0;
            boolean rightFree = (seats & RIGHT) == 0;
            int groups = 0;
            if (leftFree && rightFree) {
                groups = 2;
            } else if (leftFree || middleFree || rightFree) {
                groups = 1;
            }
            total += groups;
        }
        return total;
    }
}

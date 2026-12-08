class Solution {
    private static final int LEFT = (1 << 2) | (1 << 3) | (1 << 4) | (1 << 5);
    private static final int MIDDLE = (1 << 4) | (1 << 5) | (1 << 6) | (1 << 7);
    private static final int RIGHT = (1 << 6) | (1 << 7) | (1 << 8) | (1 << 9);

    public int maxNumberOfFamilies(int n, int[][] reservedSeats) {
        Map<Integer, Integer> taken = new HashMap<>();
        for (int[] reserved : reservedSeats) {
            taken.merge(reserved[0], 1 << reserved[1], (a, b) -> a | b);
        }
        // Every row nobody touched seats two groups.
        long total = 2L * (n - taken.size());
        for (int seats : taken.values()) {
            boolean leftFree = (seats & LEFT) == 0;
            boolean rightFree = (seats & RIGHT) == 0;
            if (leftFree && rightFree) {
                total += 2;
            } else if (leftFree || rightFree || (seats & MIDDLE) == 0) {
                total += 1;
            }
        }
        return (int) total;
    }
}

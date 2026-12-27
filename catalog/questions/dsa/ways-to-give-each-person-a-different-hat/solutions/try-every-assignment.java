class Solution {
    private final boolean[] taken = new boolean[41];

    public int numberWays(int[][] hats) {
        return (int) (place(hats, 0) % 1_000_000_007L);
    }

    private long place(int[][] hats, int person) {
        if (person == hats.length) return 1;
        long total = 0;
        for (int hat : hats[person]) {
            if (!taken[hat]) {
                taken[hat] = true;
                total += place(hats, person + 1);
                taken[hat] = false;
            }
        }
        return total;
    }
}

class Solution {
    public int createSortedArray(int[] instructions) {
        final long MOD = 1_000_000_007L;
        int size = 0;
        for (int v : instructions) {
            size = Math.max(size, v);
        }
        int[] tally = new int[size + 1]; // tally[v]: how many times v is in the container
        long cost = 0;
        for (int value : instructions) {
            int less = 0;
            for (int v = 1; v < value; v++) {
                less += tally[v];
            }
            int greater = 0;
            for (int v = value + 1; v <= size; v++) {
                greater += tally[v];
            }
            cost = (cost + Math.min(less, greater)) % MOD;
            tally[value]++;
        }
        return (int) cost;
    }
}

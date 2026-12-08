class Solution {
    public int createSortedArray(int[] instructions) {
        final long MOD = 1_000_000_007L;
        int size = 0;
        for (int v : instructions) {
            size = Math.max(size, v);
        }
        int[] tree = new int[size + 1];
        long cost = 0;
        for (int seen = 0; seen < instructions.length; seen++) {
            int value = instructions[seen];
            long less = 0;
            for (int i = value - 1; i > 0; i -= i & -i) {
                less += tree[i];
            }
            long atMost = 0;
            for (int i = value; i > 0; i -= i & -i) {
                atMost += tree[i];
            }
            long greater = seen - atMost;
            cost = (cost + Math.min(less, greater)) % MOD;
            for (int i = value; i <= size; i += i & -i) {
                tree[i]++;
            }
        }
        return (int) cost;
    }
}

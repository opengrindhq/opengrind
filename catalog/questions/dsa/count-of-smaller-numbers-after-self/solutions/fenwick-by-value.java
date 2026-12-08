class Solution {
    public int[] countSmaller(int[] nums) {
        final int OFFSET = 10001;  // maps values from -10^4 to 10^4 onto positions 1 to 20001
        final int SIZE = 20001;
        int[] tree = new int[SIZE + 1];  // Fenwick tree: how many values have been seen at each position
        int[] counts = new int[nums.length];
        for (int i = nums.length - 1; i >= 0; i--) {
            int pos = nums[i] + OFFSET;
            int total = 0;
            for (int j = pos - 1; j > 0; j -= j & -j) {
                total += tree[j];
            }
            counts[i] = total;
            for (int j = pos; j <= SIZE; j += j & -j) {
                tree[j]++;
            }
        }
        return counts;
    }
}

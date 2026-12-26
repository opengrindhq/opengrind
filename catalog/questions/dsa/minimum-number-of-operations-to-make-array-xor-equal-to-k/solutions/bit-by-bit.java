class Solution {
    public int minOperations(int[] nums, int k) {
        int operations = 0;
        for (int bit = 0; bit < 20; bit++) {
            int ones = 0;
            for (int x : nums) ones += (x >> bit) & 1;
            if (ones % 2 != ((k >> bit) & 1)) operations++;
        }
        return operations;
    }
}

class Solution {
    public int minOperations(int[] nums) {
        int[] bits = nums.clone();
        int n = bits.length;
        int count = 0;
        for (int i = 0; i + 2 < n; i++) {
            if (bits[i] == 0) {
                // This window is the only one that can fix entry i, so it is forced.
                for (int j = i; j < i + 3; j++) bits[j] ^= 1;
                count++;
            }
        }
        for (int x : bits) {
            if (x == 0) return -1;
        }
        return count;
    }
}

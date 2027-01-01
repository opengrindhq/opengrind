class Solution {
    public boolean hasTrailingZeros(int[] nums) {
        int evens = 0;
        for (int x : nums) {
            int last = x % 2;
            if (last == 0) evens++;
        }
        return evens >= 2;
    }
}

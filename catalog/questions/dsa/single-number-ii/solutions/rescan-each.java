class Solution {
    public int singleNumber(int[] nums) {
        for (int x : nums) {
            int count = 0;
            for (int y : nums) {
                if (y == x) count++;
            }
            if (count == 1) return x;
        }
        return 0;  // never reached: one value appears once
    }
}

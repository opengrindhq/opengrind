class Solution {
    public int majorityElement(int[] nums) {
        int half = nums.length / 2;
        for (int value : nums) {
            int count = 0;
            for (int other : nums) {
                if (other == value) count++;
            }
            if (count > half) return value;
        }
        return 0; // never reached: a majority value is promised
    }
}

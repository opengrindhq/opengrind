class Solution {
    public int[] removeElement(int[] nums, int val) {
        int[] kept = new int[nums.length];
        int count = 0;
        for (int number : nums) {
            if (number != val) {
                kept[count++] = number;
            }
        }
        return java.util.Arrays.copyOf(kept, count);
    }
}

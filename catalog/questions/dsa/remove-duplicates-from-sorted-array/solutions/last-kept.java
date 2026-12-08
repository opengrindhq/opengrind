class Solution {
    public int[] removeDuplicates(int[] nums) {
        int[] kept = new int[nums.length];
        int count = 0;
        for (int value : nums) {
            if (count == 0 || kept[count - 1] != value) {
                kept[count++] = value;
            }
        }
        return Arrays.copyOf(kept, count);
    }
}

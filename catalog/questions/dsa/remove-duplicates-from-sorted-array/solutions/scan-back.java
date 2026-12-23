class Solution {
    public int[] removeDuplicates(int[] nums) {
        int[] kept = new int[nums.length];
        int count = 0;
        for (int value : nums) {
            boolean found = false;
            for (int j = 0; j < count && !found; j++) {
                found = kept[j] == value;
            }
            if (!found) {
                kept[count++] = value;
            }
        }
        return Arrays.copyOf(kept, count);
    }
}

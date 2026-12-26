class Solution {
    public int[] reverseArray(int[] nums) {
        int[] result = new int[nums.length];
        int placed = 0;
        for (int value : nums) {
            // Every value already placed shifts one place right.
            System.arraycopy(result, 0, result, 1, placed);
            result[0] = value;
            placed++;
        }
        return result;
    }
}

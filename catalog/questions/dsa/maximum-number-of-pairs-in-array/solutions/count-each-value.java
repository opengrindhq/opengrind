class Solution {
    public int[] numberOfPairs(int[] nums) {
        int[] counts = new int[101];
        for (int value : nums) {
            int count = counts[value] + 1;
            counts[value] = count;
        }
        int pairs = 0, leftover = 0;
        for (int count : counts) {
            pairs += count / 2;
            leftover += count % 2;
        }
        return new int[]{pairs, leftover};
    }
}

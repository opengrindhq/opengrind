class Solution {
    public int[] numberOfPairs(int[] nums) {
        int[] count = new int[101];
        for (int value : nums) {
            count[value]++;
        }
        int pairs = 0, leftover = 0;
        for (int c : count) {
            pairs += c / 2;
            leftover += c % 2;
        }
        return new int[]{pairs, leftover};
    }
}

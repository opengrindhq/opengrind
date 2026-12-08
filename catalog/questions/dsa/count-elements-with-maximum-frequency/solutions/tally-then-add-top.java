class Solution {
    public int maxFrequencyElements(int[] nums) {
        Map<Integer, Integer> tally = new HashMap<>();
        for (int x : nums) tally.merge(x, 1, Integer::sum);
        int top = 0;
        for (int c : tally.values()) top = Math.max(top, c);
        int total = 0;
        for (int c : tally.values()) {
            if (c == top) total += c;
        }
        return total;
    }
}

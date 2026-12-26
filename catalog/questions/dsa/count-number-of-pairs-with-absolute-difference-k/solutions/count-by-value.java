class Solution {
    public int countKDifference(int[] nums, int k) {
        Map<Integer, Integer> copies = new HashMap<>();
        for (int x : nums) copies.merge(x, 1, Integer::sum);
        int pairs = 0;
        for (Map.Entry<Integer, Integer> entry : copies.entrySet()) {
            int value = entry.getKey();
            int count = entry.getValue();
            // Look only k above, never k below: each pair is counted once, from its smaller value.
            int partner = value + k;
            int matches = copies.getOrDefault(partner, 0);
            int added = count * matches;
            pairs += added;
        }
        return pairs;
    }
}

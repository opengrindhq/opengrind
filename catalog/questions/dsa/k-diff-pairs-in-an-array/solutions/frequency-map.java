class Solution {
    public int findPairs(int[] nums, int k) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) {
            counts.merge(x, 1, Integer::sum);
        }
        int pairs = 0;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int value = entry.getKey();
            int count = entry.getValue();
            if (k == 0) {
                // The partner is the same value, so it has to appear twice.
                if (count > 1) {
                    pairs++;
                }
            } else {
                int partner = value + k;
                if (counts.containsKey(partner)) {
                    pairs++;
                }
            }
        }
        return pairs;
    }
}

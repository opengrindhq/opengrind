class Solution {
    public int findPairs(int[] nums, int k) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) {
            counts.merge(x, 1, Integer::sum);
        }
        int pairs = 0;
        for (Map.Entry<Integer, Integer> e : counts.entrySet()) {
            if (k == 0) {
                if (e.getValue() > 1) {
                    pairs++;
                }
            } else if (counts.containsKey(e.getKey() + k)) {
                pairs++;
            }
        }
        return pairs;
    }
}

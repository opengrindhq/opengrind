class Solution {
    public int numIdenticalPairs(int[] nums) {
        Map<Integer, Integer> seen = new HashMap<>();
        int pairs = 0;
        for (int value : nums) {
            int before = seen.getOrDefault(value, 0);
            pairs += before;
            seen.put(value, before + 1);
        }
        return pairs;
    }
}

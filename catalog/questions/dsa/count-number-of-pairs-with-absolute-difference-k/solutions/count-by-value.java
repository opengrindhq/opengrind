class Solution {
    public int countKDifference(int[] nums, int k) {
        Map<Integer, Integer> freq = new HashMap<>();
        for (int x : nums) freq.merge(x, 1, Integer::sum);
        int total = 0;
        for (Map.Entry<Integer, Integer> e : freq.entrySet()) {
            total += e.getValue() * freq.getOrDefault(e.getKey() + k, 0);
        }
        return total;
    }
}

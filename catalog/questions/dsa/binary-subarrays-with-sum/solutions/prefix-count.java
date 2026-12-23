class Solution {
    public int numSubarraysWithSum(int[] nums, int goal) {
        HashMap<Integer, Integer> seen = new HashMap<>();
        seen.put(0, 1);
        int prefix = 0;
        long answer = 0;
        for (int x : nums) {
            prefix += x;
            int need = prefix - goal;  // the total just before a stretch that ends here and sums to goal
            int found = seen.getOrDefault(need, 0);
            answer += found;
            seen.merge(prefix, 1, Integer::sum);
        }
        return (int) answer;
    }
}

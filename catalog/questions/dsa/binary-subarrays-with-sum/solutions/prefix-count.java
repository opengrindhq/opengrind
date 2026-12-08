class Solution {
    public int numSubarraysWithSum(int[] nums, int goal) {
        HashMap<Integer, Integer> seen = new HashMap<>();
        seen.put(0, 1);
        int prefix = 0;
        long answer = 0;
        for (int x : nums) {
            prefix += x;
            answer += seen.getOrDefault(prefix - goal, 0);
            seen.merge(prefix, 1, Integer::sum);
        }
        return (int) answer;
    }
}

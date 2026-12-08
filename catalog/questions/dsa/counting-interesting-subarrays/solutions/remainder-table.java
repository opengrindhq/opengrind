class Solution {
    public long countInterestingSubarrays(int[] nums, int modulo, int k) {
        HashMap<Integer, Long> seen = new HashMap<>();  // how many earlier running counts had each remainder
        seen.put(0, 1L);                                 // the empty start, before the first position
        int count = 0;                                   // running count of marked positions, kept mod modulo
        long answer = 0;
        for (int x : nums) {
            if (x % modulo == k) count = (count + 1) % modulo;
            int need = ((count - k) % modulo + modulo) % modulo;
            answer += seen.getOrDefault(need, 0L);
            seen.merge(count, 1L, Long::sum);
        }
        return answer;
    }
}

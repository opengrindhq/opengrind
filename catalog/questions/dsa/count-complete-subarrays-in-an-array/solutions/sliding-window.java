class Solution {
    public int countCompleteSubarrays(int[] nums) {
        int n = nums.length;
        Set<Integer> all = new HashSet<>();
        for (int x : nums) all.add(x);
        int need = all.size();
        Map<Integer, Integer> counts = new HashMap<>();
        long total = 0;
        int end = 0;
        for (int start = 0; start < n; start++) {
            while (end < n && counts.size() < need) {
                counts.merge(nums[end], 1, Integer::sum);
                end++;
            }
            if (counts.size() < need) break;
            int first = end - 1;  // where the shortest complete stretch from start ends; every later end works too
            int works = n - first;
            total += works;
            int leaving = nums[start];
            int left = counts.get(leaving) - 1;
            if (left == 0) counts.remove(leaving);
            else counts.put(leaving, left);
        }
        return (int) total;
    }
}

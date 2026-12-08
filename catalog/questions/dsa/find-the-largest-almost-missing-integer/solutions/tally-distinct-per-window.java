class Solution {
    public int largestInteger(int[] nums, int k) {
        Map<Integer, Integer> tally = new HashMap<>();
        for (int start = 0; start + k <= nums.length; start++) {
            Set<Integer> distinct = new HashSet<>();
            for (int i = start; i < start + k; i++) distinct.add(nums[i]);
            for (int x : distinct) tally.merge(x, 1, Integer::sum);
        }
        int best = -1;
        for (Map.Entry<Integer, Integer> entry : tally.entrySet())
            if (entry.getValue() == 1 && entry.getKey() > best) best = entry.getKey();
        return best;
    }
}

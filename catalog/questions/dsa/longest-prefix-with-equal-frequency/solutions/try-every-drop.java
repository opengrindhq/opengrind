class Solution {
    public int longestEqualPrefix(int[] nums) {
        Map<Integer, Integer> count = new HashMap<>();
        int best = 0;
        for (int i = 0; i < nums.length; i++) {
            int size = i + 1;
            count.merge(nums[i], 1, Integer::sum);
            for (int v : count.keySet()) {
                Set<Integer> left = new HashSet<>(); // the different counts left after one copy of v goes
                for (Map.Entry<Integer, Integer> entry : count.entrySet()) {
                    int c = entry.getValue();
                    if (entry.getKey() == v) c--;
                    if (c > 0) left.add(c);
                }
                if (left.size() <= 1) {
                    best = size;
                    break;
                }
            }
        }
        return best;
    }
}

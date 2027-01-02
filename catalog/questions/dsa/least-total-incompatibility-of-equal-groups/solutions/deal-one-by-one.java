class Solution {
    private static final int INF = Integer.MAX_VALUE;
    private int size;
    private List<List<Integer>> groups;

    public int minimumIncompatibility(int[] nums, int k) {
        size = nums.length / k;
        groups = new ArrayList<>();
        for (int g = 0; g < k; g++) groups.add(new ArrayList<>());
        int answer = deal(nums, 0);
        return answer == INF ? -1 : answer;
    }

    // The least total over every way to deal out nums from i on, with the values before it already in groups.
    private int deal(int[] nums, int i) {
        if (i == nums.length) {
            int total = 0;
            for (List<Integer> group : groups) total += Collections.max(group) - Collections.min(group);
            return total;
        }
        int least = INF;
        for (List<Integer> group : groups) {
            if (group.size() == size || group.contains(nums[i])) continue;
            group.add(nums[i]);
            least = Math.min(least, deal(nums, i + 1));
            group.remove(group.size() - 1);
        }
        return least;
    }
}

class Solution {
    private static final int INF = 1000000000;
    private List<Map<Integer, Integer>> groups;
    private int[] sizes;
    private int[] later;

    public int minChanges(int[] nums, int k) {
        groups = new ArrayList<>();
        sizes = new int[k];
        for (int j = 0; j < k; j++) groups.add(new HashMap<>());
        for (int i = 0; i < nums.length; i++) {
            groups.get(i % k).merge(nums[i], 1, Integer::sum);
            sizes[i % k]++;
        }
        // later[j] is what groups j, j + 1, ... cost when each simply keeps its most common value.
        later = new int[k + 1];
        for (int j = k - 1; j >= 0; j--) {
            later[j] = later[j + 1] + sizes[j] - Collections.max(groups.get(j).values());
        }
        int result = choose(0, 0);
        return result;
    }

    private int choose(int j, int made) {
        if (j == groups.size()) return made == 0 ? 0 : INF;
        int size = sizes[j];
        // A value the group doesn't hold can cancel any XOR, so the later groups are free to keep their most common value.
        int best = size + later[j + 1];
        for (Map.Entry<Integer, Integer> held : groups.get(j).entrySet()) {
            int v = held.getKey();
            int cost = size - held.getValue();
            int after = choose(j + 1, made ^ v);
            int total = cost + after;
            best = Math.min(best, total);
        }
        return best;
    }
}

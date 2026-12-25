class Solution {
    private int[] parent;

    private int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    public int[] lexicographicallySmallestArray(int[] nums, int limit) {
        int n = nums.length;
        parent = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
        }

        // Positions whose values are within the limit can trade, so they go in one group.
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int gap = Math.abs(nums[i] - nums[j]);
                if (gap <= limit) {
                    parent[find(i)] = find(j);
                }
            }
        }

        Map<Integer, List<Integer>> groups = new HashMap<>();
        for (int pos = 0; pos < n; pos++) {
            groups.computeIfAbsent(find(pos), root -> new ArrayList<>()).add(pos);
        }

        int[] answer = nums.clone();
        for (List<Integer> positions : groups.values()) {
            int[] values = new int[positions.size()];
            for (int t = 0; t < values.length; t++) {
                values[t] = nums[positions.get(t)];
            }
            Arrays.sort(values);
            for (int t = 0; t < values.length; t++) {
                int pos = positions.get(t);
                int value = values[t];
                answer[pos] = value;
            }
        }
        return answer;
    }
}

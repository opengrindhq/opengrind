class Solution {
    public List<List<Integer>> groupThePeople(int[] groupSizes) {
        int n = groupSizes.length;
        boolean[] placed = new boolean[n];
        List<List<Integer>> groups = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            if (placed[i]) continue;
            int size = groupSizes[i];
            List<Integer> group = new ArrayList<>();
            group.add(i);
            placed[i] = true;
            for (int j = i + 1; j < n; j++) {
                if (group.size() == size) break;
                if (!placed[j] && groupSizes[j] == size) {
                    placed[j] = true;
                    group.add(j);
                }
            }
            groups.add(group);
        }
        return groups;
    }
}

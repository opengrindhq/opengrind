class Solution {
    public boolean leavesSameLevel(int[] values) {
        int n = values.length;
        List<Integer> reals = new ArrayList<>();
        for (int j = 0; j < n; j++) {
            if (values[j] != -1) reals.add(j);
        }
        int[] depth = new int[reals.size()];
        for (int k = 1; k < reals.size(); k++) {
            int j = reals.get(k);
            int parent = (j - 1) / 2;
            depth[k] = depth[parent] + 1;
        }
        Set<Integer> leafDepths = new HashSet<>();
        for (int k = 0; k < reals.size(); k++) {
            int left = 2 * k + 1, right = 2 * k + 2;
            boolean noLeft = left >= n || values[left] == -1;
            boolean noRight = right >= n || values[right] == -1;
            boolean isLeaf = noLeft && noRight;
            if (isLeaf) leafDepths.add(depth[k]);
        }
        return leafDepths.size() == 1;
    }
}

class Solution {
    public boolean leavesSameLevel(int[] values) {
        int n = values.length;
        List<Integer> reals = new ArrayList<>();
        for (int j = 0; j < n; j++) {
            if (values[j] != -1) reals.add(j);
        }
        Set<Integer> leafDepths = new HashSet<>();
        for (int k = 0; k < reals.size(); k++) {
            int left = 2 * k + 1, right = 2 * k + 2;
            boolean noLeft = left >= n || values[left] == -1;
            boolean noRight = right >= n || values[right] == -1;
            boolean isLeaf = noLeft && noRight;
            if (isLeaf) {
                int leaf = reals.get(k);
                int entry = leaf;
                int steps = 0;
                while (entry != 0) {
                    int parent = (entry - 1) / 2;
                    entry = reals.get(parent);
                    steps++;
                }
                leafDepths.add(steps);
            }
        }
        return leafDepths.size() == 1;
    }
}

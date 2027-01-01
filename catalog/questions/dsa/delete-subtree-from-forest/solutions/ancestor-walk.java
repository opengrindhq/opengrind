class Solution {
    public List<Integer> deleteSubtree(int[] parents, int target) {
        List<Integer> kept = new ArrayList<>();
        for (int i = 0; i < parents.length; i++) {
            int node = i;
            boolean doomed = false;
            while (node != -1) {
                if (node == target) {
                    doomed = true;
                    break;
                }
                node = parents[node];
            }
            if (!doomed) kept.add(i);
        }
        return kept;
    }
}

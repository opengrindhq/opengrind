class Solution {
    private final Map<List<Integer>, Integer> ids = new HashMap<>();

    private int nodeId(List<Integer> childIds) {
        Collections.sort(childIds);
        Integer found = ids.get(childIds);
        if (found != null) return found;
        int number = ids.size();
        ids.put(childIds, number);
        return number;
    }

    private int subtreeId(int u, List<List<Integer>> kids) {
        List<Integer> childIds = new ArrayList<>();
        for (int c : kids.get(u)) childIds.add(subtreeId(c, kids));
        return nodeId(childIds);
    }

    private int buildWithGraft(int v, int leaf, int graft, List<List<Integer>> kids) {
        List<Integer> childIds = new ArrayList<>();
        // A leaf has no children of its own, so the hung branch is its only child.
        if (v == leaf) childIds.add(graft);
        for (int c : kids.get(v)) childIds.add(buildWithGraft(c, leaf, graft, kids));
        return nodeId(childIds);
    }

    private List<List<Integer>> childrenOf(int[] parent) {
        List<List<Integer>> kids = new ArrayList<>();
        for (int i = 0; i < parent.length; i++) kids.add(new ArrayList<>());
        for (int i = 0; i < parent.length; i++) {
            if (parent[i] != -1) kids.get(parent[i]).add(i);
        }
        return kids;
    }

    public int countDistinctTransplants(int[] firstParent, int[] secondParent) {
        ids.clear();
        List<List<Integer>> kids1 = childrenOf(firstParent);
        List<List<Integer>> kids2 = childrenOf(secondParent);
        int root1 = 0;
        for (int i = 0; i < firstParent.length; i++) {
            if (firstParent[i] == -1) root1 = i;
        }
        Set<Integer> seen = new HashSet<>();
        for (int leaf = 0; leaf < firstParent.length; leaf++) {
            if (!kids1.get(leaf).isEmpty()) continue;
            for (int u = 0; u < secondParent.length; u++) {
                int graft = subtreeId(u, kids2);
                int shape = buildWithGraft(root1, leaf, graft, kids1);
                seen.add(shape);
            }
        }
        return seen.size();
    }
}

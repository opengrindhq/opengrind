class Solution {
    // A tree is the list of its children's trees, so a leaf has an empty list.
    private static class Tree {
        final List<Tree> kids = new ArrayList<>();
    }

    private List<List<Integer>> childrenOf(int[] parent) {
        List<List<Integer>> kids = new ArrayList<>();
        for (int i = 0; i < parent.length; i++) kids.add(new ArrayList<>());
        for (int i = 0; i < parent.length; i++) {
            if (parent[i] != -1) kids.get(parent[i]).add(i);
        }
        return kids;
    }

    private Tree branch(int u, List<List<Integer>> kids2) {
        Tree tree = new Tree();
        for (int c : kids2.get(u)) tree.kids.add(branch(c, kids2));
        return tree;
    }

    private Tree build(int v, int leaf, Tree graft, List<List<Integer>> kids1) {
        Tree tree = new Tree();
        // A leaf has no children of its own, so the hung branch is its only child.
        if (v == leaf) tree.kids.add(graft);
        for (int c : kids1.get(v)) tree.kids.add(build(c, leaf, graft, kids1));
        return tree;
    }

    private boolean sameShape(Tree a, Tree b) {
        if (a.kids.size() != b.kids.size()) return false;
        List<Tree> free = new ArrayList<>(b.kids); // children of b that have no partner yet
        for (Tree child : a.kids) {
            int partner = -1;
            for (int i = 0; i < free.size(); i++) {
                if (sameShape(child, free.get(i))) {
                    partner = i;
                    break;
                }
            }
            if (partner == -1) return false;
            free.remove(partner);
        }
        return true;
    }

    public int countDistinctTransplants(int[] firstParent, int[] secondParent) {
        List<List<Integer>> kids1 = childrenOf(firstParent);
        List<List<Integer>> kids2 = childrenOf(secondParent);
        int root1 = 0;
        for (int i = 0; i < firstParent.length; i++) {
            if (firstParent[i] == -1) root1 = i;
        }
        List<Tree> trees = new ArrayList<>();
        for (int leaf = 0; leaf < firstParent.length; leaf++) {
            if (!kids1.get(leaf).isEmpty()) continue;
            for (int u = 0; u < secondParent.length; u++) {
                trees.add(build(root1, leaf, branch(u, kids2), kids1));
            }
        }

        List<Tree> kept = new ArrayList<>();
        for (Tree tree : trees) {
            int match = -1;
            for (int i = 0; i < kept.size(); i++) {
                if (sameShape(tree, kept.get(i))) {
                    match = i;
                    break;
                }
            }
            if (match == -1) { // a new shape
                match = kept.size();
                kept.add(tree);
            }
        }
        return kept.size();
    }
}

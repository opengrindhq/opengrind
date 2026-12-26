class Solution {
    private static final Node ZERO = new Node(false, true);

    public Node logicalOr(Node tree1, Node tree2) {
        if (tree1.isLeaf && tree1.val) return tree1;
        if (tree2.isLeaf && tree2.val) return tree2;
        if (tree1.isLeaf && tree2.isLeaf) return tree1;
        Node[] pa = quarters(tree1);
        Node[] pb = quarters(tree2);
        Node[] out = new Node[4];
        for (int i = 0; i < 4; i++) out[i] = logicalOr(pa[i], pb[i]);
        boolean same = out[0].isLeaf && out[1].isLeaf && out[2].isLeaf && out[3].isLeaf
                && out[0].val == out[1].val && out[1].val == out[2].val && out[2].val == out[3].val;
        if (same) return new Node(out[0].val, true);
        return new Node(false, false, out[0], out[1], out[2], out[3]);
    }

    private static Node[] quarters(Node n) {
        if (n.isLeaf) return new Node[] {ZERO, ZERO, ZERO, ZERO};
        return new Node[] {n.topLeft, n.topRight, n.bottomLeft, n.bottomRight};
    }
}

class Solution {
public:
    Node* logicalOr(Node* tree1, Node* tree2) {
        if (tree1->isLeaf && tree1->val) return tree1;
        if (tree2->isLeaf && tree2->val) return tree2;
        if (tree1->isLeaf && tree2->isLeaf) return tree1;
        Node* pa[4];
        Node* pb[4];
        quarters(tree1, pa);
        quarters(tree2, pb);
        Node* out[4];
        for (int i = 0; i < 4; i++) out[i] = logicalOr(pa[i], pb[i]);
        bool same = out[0]->isLeaf && out[1]->isLeaf && out[2]->isLeaf && out[3]->isLeaf &&
                    out[0]->val == out[1]->val && out[1]->val == out[2]->val && out[2]->val == out[3]->val;
        if (same) return new Node(out[0]->val, true);
        return new Node(false, false, out[0], out[1], out[2], out[3]);
    }

private:
    static void quarters(Node* n, Node* out[4]) {
        static Node zero(false, true);
        if (n->isLeaf) {
            for (int i = 0; i < 4; i++) out[i] = &zero;
            return;
        }
        out[0] = n->topLeft;
        out[1] = n->topRight;
        out[2] = n->bottomLeft;
        out[3] = n->bottomRight;
    }
};

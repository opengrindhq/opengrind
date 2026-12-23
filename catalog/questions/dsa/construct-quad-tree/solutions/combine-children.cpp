class Solution {
public:
    Node* construct(vector<vector<int>>& grid) {
        return build(grid, 0, 0, (int)grid.size());
    }

private:
    Node* build(vector<vector<int>>& grid, int r, int c, int size) {
        if (size == 1) return new Node(grid[r][c] == 1, true);
        int h = size / 2;
        Node* tl = build(grid, r, c, h);
        Node* tr = build(grid, r, c + h, h);
        Node* bl = build(grid, r + h, c, h);
        Node* br = build(grid, r + h, c + h, h);
        bool leaves = tl->isLeaf && tr->isLeaf && bl->isLeaf && br->isLeaf;
        bool uniform = leaves && tl->val == tr->val && tr->val == bl->val && bl->val == br->val;
        Node* node;
        if (uniform) {
            node = new Node(tl->val, true);
        } else {
            node = new Node(false, false, tl, tr, bl, br);
        }
        return node;
    }
};

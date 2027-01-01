#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    // A tree is the list of its children's trees, so a leaf has an empty list.
    struct Tree {
        vector<Tree> kids;
    };

    vector<vector<int>> childrenOf(const vector<int>& parent) {
        vector<vector<int>> kids(parent.size());
        for (int i = 0; i < (int)parent.size(); i++) {
            if (parent[i] != -1) kids[parent[i]].push_back(i);
        }
        return kids;
    }

    Tree branch(int u, const vector<vector<int>>& kids2) {
        Tree tree;
        for (int c : kids2[u]) tree.kids.push_back(branch(c, kids2));
        return tree;
    }

    Tree build(int v, int leaf, const Tree& graft, const vector<vector<int>>& kids1) {
        Tree tree;
        // A leaf has no children of its own, so the hung branch is its only child.
        if (v == leaf) tree.kids.push_back(graft);
        for (int c : kids1[v]) tree.kids.push_back(build(c, leaf, graft, kids1));
        return tree;
    }

    bool sameShape(const Tree& a, const Tree& b) {
        if (a.kids.size() != b.kids.size()) return false;
        vector<const Tree*> free;  // children of b that have no partner yet
        for (const Tree& other : b.kids) free.push_back(&other);
        for (const Tree& child : a.kids) {
            int partner = -1;
            for (int i = 0; i < (int)free.size(); i++) {
                if (sameShape(child, *free[i])) {
                    partner = i;
                    break;
                }
            }
            if (partner == -1) return false;
            free.erase(free.begin() + partner);
        }
        return true;
    }

    int countDistinctTransplants(vector<int>& firstParent, vector<int>& secondParent) {
        vector<vector<int>> kids1 = childrenOf(firstParent);
        vector<vector<int>> kids2 = childrenOf(secondParent);
        int root1 = (int)(find(firstParent.begin(), firstParent.end(), -1) - firstParent.begin());
        vector<Tree> trees;
        for (int leaf = 0; leaf < (int)firstParent.size(); leaf++) {
            if (!kids1[leaf].empty()) continue;
            for (int u = 0; u < (int)secondParent.size(); u++) {
                trees.push_back(build(root1, leaf, branch(u, kids2), kids1));
            }
        }

        vector<Tree> kept;
        for (const Tree& tree : trees) {
            int match = -1;
            for (int i = 0; i < (int)kept.size(); i++) {
                if (sameShape(tree, kept[i])) {
                    match = i;
                    break;
                }
            }
            if (match == -1) {  // a new shape
                match = (int)kept.size();
                kept.push_back(tree);
            }
        }
        return (int)kept.size();
    }
};

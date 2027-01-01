#include <algorithm>
#include <map>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    map<vector<int>, int> ids;

    int nodeId(vector<int> childIds) {
        sort(childIds.begin(), childIds.end());
        auto found = ids.find(childIds);
        if (found != ids.end()) return found->second;
        int number = (int)ids.size();
        ids[childIds] = number;
        return number;
    }

    int subtreeId(int u, const vector<vector<int>>& kids) {
        vector<int> childIds;
        for (int c : kids[u]) childIds.push_back(subtreeId(c, kids));
        return nodeId(childIds);
    }

    int buildWithGraft(int v, int leaf, int graft, const vector<vector<int>>& kids) {
        // A leaf has no children of its own, so the hung branch is its only child.
        if (v == leaf) return nodeId({graft});
        vector<int> childIds;
        for (int c : kids[v]) childIds.push_back(buildWithGraft(c, leaf, graft, kids));
        return nodeId(childIds);
    }

    vector<vector<int>> childrenOf(const vector<int>& parent) {
        vector<vector<int>> kids(parent.size());
        for (int i = 0; i < (int)parent.size(); i++) {
            if (parent[i] != -1) kids[parent[i]].push_back(i);
        }
        return kids;
    }

    int countDistinctTransplants(vector<int>& firstParent, vector<int>& secondParent) {
        ids.clear();
        vector<vector<int>> kids1 = childrenOf(firstParent);
        vector<vector<int>> kids2 = childrenOf(secondParent);
        int root1 = (int)(find(firstParent.begin(), firstParent.end(), -1) - firstParent.begin());
        set<int> seen;
        for (int leaf = 0; leaf < (int)firstParent.size(); leaf++) {
            if (!kids1[leaf].empty()) continue;
            for (int u = 0; u < (int)secondParent.size(); u++) {
                int graft = subtreeId(u, kids2);
                int shape = buildWithGraft(root1, leaf, graft, kids1);
                seen.insert(shape);
            }
        }
        return (int)seen.size();
    }
};

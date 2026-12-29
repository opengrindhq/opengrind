#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> removeLeaves(vector<int>& tree) {
        vector<int> value{tree[0]};
        vector<vector<int>> children(1);
        size_t pos = 1;
        for (size_t u = 0; u < value.size(); u++) {
            int count = tree[pos++];
            for (int j = 0; j < count; j++) {
                value.push_back(tree[pos++]);
                children.push_back({});
                children[u].push_back((int)value.size() - 1);
            }
        }
        vector<vector<int>> levels;
        if (children[0].empty()) return levels;
        vector<int> level{0};
        while (!level.empty()) {
            vector<int> row;
            for (int u : level) row.push_back(value[u]);
            levels.push_back(row);
            vector<int> next;
            for (int parent : level)
                for (int c : children[parent])
                    if (!children[c].empty()) next.push_back(c);
            level = next;
        }
        return levels;
    }
};

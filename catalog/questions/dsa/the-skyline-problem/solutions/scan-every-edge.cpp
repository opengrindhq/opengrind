#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> getSkyline(vector<vector<int>>& buildings) {
        vector<vector<int>> keys;
        set<int> edges;  // in order, each position once
        for (auto& b : buildings) {
            edges.insert(b[0]);
            edges.insert(b[1]);
        }
        for (int x : edges) {
            int height = 0;  // the ground, when nothing stands here
            for (auto& b : buildings) {
                // A building stands from its left edge up to, but not at, its right edge.
                bool standing = b[0] <= x && x < b[1];
                if (standing) height = max(height, b[2]);
            }
            if (keys.empty() || keys.back()[1] != height) keys.push_back({x, height});
        }
        return keys;
    }
};

#include <algorithm>
#include <climits>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> restoreArray(vector<vector<int>>& adjacentPairs) {
        unordered_map<int, vector<int>> neighbours;
        for (auto& p : adjacentPairs) {
            int a = p[0], b = p[1];
            vector<int>& nearA = neighbours[a];
            vector<int>& nearB = neighbours[b];
            nearA.push_back(b);
            nearB.push_back(a);
        }

        // The two ends of the row are the values with only one neighbour. Start from the smaller end.
        int cur = INT_MAX;
        for (auto& entry : neighbours) {
            if (entry.second.size() == 1) cur = min(cur, entry.first);
        }
        vector<int> result = {cur};
        int prev = INT_MIN;  // no real value is this small
        while (result.size() < adjacentPairs.size() + 1) {
            // Step to the neighbour we did not just come from.
            const vector<int>& near = neighbours[cur];
            int nxt = cur;
            for (int v : near) {
                if (v != prev) {
                    nxt = v;
                    break;
                }
            }
            result.push_back(nxt);
            prev = cur;
            cur = nxt;
        }
        return result;
    }
};

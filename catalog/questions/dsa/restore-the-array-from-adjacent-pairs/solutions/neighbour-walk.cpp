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
            neighbours[p[0]].push_back(p[1]);
            neighbours[p[1]].push_back(p[0]);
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
            int next = cur;
            for (int v : neighbours[cur]) {
                if (v != prev) {
                    next = v;
                    break;
                }
            }
            result.push_back(next);
            prev = cur;
            cur = next;
        }
        return result;
    }
};

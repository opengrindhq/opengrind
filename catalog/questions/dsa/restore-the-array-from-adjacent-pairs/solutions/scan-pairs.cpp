#include <algorithm>
#include <climits>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> restoreArray(vector<vector<int>>& adjacentPairs) {
        size_t n = adjacentPairs.size() + 1;
        unordered_set<int> values;
        for (auto& pair : adjacentPairs) values.insert(pair.begin(), pair.end());

        // An end of the row appears in exactly one pair. Count each value by scanning all the pairs.
        int cur = INT_MAX;
        for (int v : values) {
            int count = 0;
            for (auto& pair : adjacentPairs) {
                if (pair[0] == v || pair[1] == v) count++;
            }
            if (count == 1) cur = min(cur, v);
        }

        vector<int> result = {cur};
        int prev = INT_MIN;  // no real value is this small
        while (result.size() < n) {
            // Find the next neighbour by scanning all the pairs again.
            int nxt = cur;
            for (auto& pair : adjacentPairs) {
                int a = pair[0], b = pair[1];
                if (cur == a && b != prev) {
                    nxt = b;
                    break;
                }
                if (cur == b && a != prev) {
                    nxt = a;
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

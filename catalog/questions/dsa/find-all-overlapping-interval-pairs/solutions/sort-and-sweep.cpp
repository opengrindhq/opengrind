#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findOverlappingPairs(vector<vector<int>>& intervals) {
        int n = intervals.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return intervals[a][0] < intervals[b][0]; });
        vector<int> active;
        vector<vector<int>> pairs;
        for (int j : order) {
            int start = intervals[j][0];
            vector<int> running;
            for (int k : active) {
                if (intervals[k][1] > start) running.push_back(k);
            }
            for (int k : running) pairs.push_back({min(k, j), max(k, j)});
            active = running;
            active.push_back(j);
        }
        return pairs;
    }
};

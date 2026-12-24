#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int findLongestChain(vector<vector<int>>& pairs) {
        vector<vector<int>> ordered = pairs;
        sort(ordered.begin(), ordered.end(),
             [](const vector<int>& x, const vector<int>& y) { return x[1] < y[1]; });
        int chain = 0;
        int lastEnd = INT_MIN;  // nothing is taken yet, so nothing is in the way
        for (const auto& p : ordered) {
            int left = p[0], right = p[1];
            // Every taken pair ends by lastEnd, so one comparison is enough.
            if (left > lastEnd) {
                chain++;
                lastEnd = right;
            }
        }
        return chain;
    }
};

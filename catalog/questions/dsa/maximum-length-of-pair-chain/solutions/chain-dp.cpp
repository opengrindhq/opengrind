#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findLongestChain(vector<vector<int>>& pairs) {
        vector<vector<int>> ordered = pairs;
        sort(ordered.begin(), ordered.end(),
             [](const vector<int>& x, const vector<int>& y) { return x[1] < y[1]; });
        int n = (int)ordered.size();
        // best[i]: the most pairs in a chain whose last pair is ordered[i].
        vector<int> best(n, 0);
        int longest = 0;
        for (int i = 0; i < n; i++) {
            int left = ordered[i][0];
            int before = 0;  // the longest chain that ends before this pair starts
            for (int j = 0; j < i; j++) {
                if (ordered[j][1] < left) before = max(before, best[j]);
            }
            best[i] = before + 1;
            longest = max(longest, best[i]);
        }
        return longest;
    }
};

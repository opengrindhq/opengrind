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
        int best = 0;
        // Each mask from 1 to 2^n - 1 names one set: bit i says whether ordered[i] is in it.
        for (long long mask = 1; mask < (1LL << n); mask++) {
            vector<vector<int>> picked;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) picked.push_back(ordered[i]);
            }
            int size = (int)picked.size();
            bool isChain = true;
            for (int k = 0; k + 1 < size; k++) {
                if (picked[k][1] >= picked[k + 1][0]) isChain = false;
            }
            if (isChain) best = max(best, size);
        }
        return best;
    }
};

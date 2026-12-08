#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long maxSum(vector<int>& arr1, vector<int>& arr2) {
        int n = arr1.size();
        auto top = [&](int i, int s) { return s == 0 ? arr1[i] : arr2[i]; };
        auto bottom = [&](int i, int s) { return s == 0 ? arr2[i] : arr1[i]; };
        long best[2] = {abs(arr1[0] - arr2[0]), abs(arr1[0] - arr2[0])};
        for (int i = 1; i < n; i++) {
            long next[2];
            for (int t = 0; t < 2; t++) {
                long fromKeep = best[0] + abs(top(i, t) - bottom(i - 1, 0));
                long fromSwap = best[1] + abs(top(i, t) - bottom(i - 1, 1));
                next[t] = max(fromKeep, fromSwap) + abs(top(i, t) - bottom(i, t));
            }
            best[0] = next[0];
            best[1] = next[1];
        }
        return max(best[0], best[1]);
    }
};

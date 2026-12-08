#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAbsValExpr(vector<int>& arr1, vector<int>& arr2) {
        int n = (int)arr1.size();
        const int signs[2] = {1, -1};
        long long best = 0;
        for (int s1 : signs) {
            for (int s2 : signs) {
                long long high = LLONG_MIN, low = LLONG_MAX;
                for (int i = 0; i < n; i++) {
                    long long score = (long long)s1 * arr1[i] + (long long)s2 * arr2[i] + i;
                    high = max(high, score);
                    low = min(low, score);
                }
                best = max(best, high - low);
            }
        }
        return (int)best;
    }
};

#include <vector>
#include <algorithm>
#include <climits>
using namespace std;

class Solution {
public:
    int minMultiplications(vector<int>& dims) {
        int count = dims.size() - 1;
        vector<vector<long long>> best(count, vector<long long>(count, 0));
        for (int span = 2; span <= count; span++) {
            for (int i = 0; i + span - 1 < count; i++) {
                int j = i + span - 1;
                long long here = LLONG_MAX;
                for (int k = i; k < j; k++) {
                    long long cost = best[i][k] + best[k + 1][j]
                        + (long long)dims[i] * dims[k + 1] * dims[j + 1];
                    here = min(here, cost);
                }
                best[i][j] = here;
            }
        }
        return (int)best[0][count - 1];
    }
};

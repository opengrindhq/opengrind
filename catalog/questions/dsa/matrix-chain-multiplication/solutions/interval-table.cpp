#include <vector>
#include <algorithm>
#include <climits>
using namespace std;

class Solution {
public:
    int minMultiplications(vector<int>& dims) {
        int count = dims.size() - 1;
        // best[i][j]: the cheapest way to multiply matrices i through j. One matrix alone costs 0.
        vector<vector<long long>> best(count, vector<long long>(count, 0));
        for (int span = 2; span <= count; span++) {
            for (int i = 0; i + span - 1 < count; i++) {
                int j = i + span - 1;
                long long cheapest = LLONG_MAX;
                for (int k = i; k < j; k++) {
                    // The last join comes after matrix k. The two sides share the size dims[k + 1].
                    long long before = best[i][k];
                    long long after = best[k + 1][j];
                    long long rows = dims[i];
                    long long shared = dims[k + 1];
                    long long cols = dims[j + 1];
                    long long join = rows * shared * cols;
                    long long total = before + after + join;
                    cheapest = min(cheapest, total);
                }
                best[i][j] = cheapest;
            }
        }
        return (int)best[0][count - 1];
    }
};

#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxYSum(vector<int>& x, vector<int>& y) {
        int n = x.size();
        int best = INT_MIN;  // no allowed triple seen yet
        for (int i = 0; i < n - 2; i++) {
            for (int j = i + 1; j < n - 1; j++) {
                for (int k = j + 1; k < n; k++) {
                    int total = y[i] + y[j] + y[k];
                    bool distinct = x[i] != x[j] && x[i] != x[k] && x[j] != x[k];
                    if (distinct && total > best) best = total;
                }
            }
        }
        return best == INT_MIN ? -1 : best;
    }
};

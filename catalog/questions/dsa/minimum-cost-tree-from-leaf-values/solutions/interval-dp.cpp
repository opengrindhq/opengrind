#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int mctFromLeafValues(vector<int>& arr) {
        int n = arr.size();
        // largest[i][j]: the largest leaf at positions i through j.
        vector<vector<int>> largest(n, vector<int>(n, 0));
        for (int i = 0; i < n; i++) {
            int top = 0;
            for (int j = i; j < n; j++) {
                top = max(top, arr[j]);
                largest[i][j] = top;
            }
        }
        // best[i][j]: the cheapest tree over the same leaves. One leaf alone costs 0.
        vector<vector<int>> best(n, vector<int>(n, 0));
        for (int length = 2; length <= n; length++) {
            for (int i = 0; i + length <= n; i++) {
                int j = i + length - 1;
                int cheapest = INT_MAX;
                for (int k = i; k < j; k++) {
                    // The last join puts leaves i to k on the left and k + 1 to j on the right.
                    int before = best[i][k];
                    int after = best[k + 1][j];
                    int left = largest[i][k];
                    int right = largest[k + 1][j];
                    int join = left * right;
                    int total = before + after + join;
                    cheapest = min(cheapest, total);
                }
                best[i][j] = cheapest;
            }
        }
        return best[0][n - 1];
    }
};

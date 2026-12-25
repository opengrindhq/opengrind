#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDotProduct(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size(), m = nums2.size();
        vector<vector<int>> chain(n, vector<int>(m, 0));  // chain[i][j]: the best score whose last pair is (i, j)
        int best = INT_MIN;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int product = nums1[i] * nums2[j];
                int before = 0;  // adding nothing is always allowed
                for (int p = 0; p < i; p++) {
                    for (int q = 0; q < j; q++) {
                        before = max(before, chain[p][q]);
                    }
                }
                chain[i][j] = product + before;
                best = max(best, chain[i][j]);
            }
        }
        return best;
    }
};

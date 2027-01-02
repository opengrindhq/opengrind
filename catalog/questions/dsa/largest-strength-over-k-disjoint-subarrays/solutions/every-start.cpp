#include <vector>
#include <algorithm>
#include <climits>
using namespace std;

class Solution {
public:
    long long maximumStrength(vector<int>& nums, int k) {
        const long long NEG = LLONG_MIN / 4;
        int n = nums.size();
        // best[j][m]: the best strength of j subarrays chosen from the first m elements.
        vector<vector<long long>> best(k + 1, vector<long long>(n + 1, NEG));
        fill(best[0].begin(), best[0].end(), 0LL);
        // totals[j][s]: the best total when subarray j starts at s and runs up to the current element.
        vector<vector<long long>> totals(k + 1, vector<long long>(n, NEG));
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            for (int j = 1; j <= min(k, i + 1); j++) {
                long long weight = (j % 2 == 1) ? (k - j + 1) : -(k - j + 1);
                long long push = weight * x;
                long long before = best[j - 1][i]; // the j - 1 subarrays before this one, all ended before x
                totals[j][i] = before + push;
                int first = i;
                for (int start = j - 1; start < i; start++) {
                    totals[j][start] += push;
                    if (totals[j][start] > totals[j][first]) first = start;
                }
                long long endingHere = totals[j][first];
                long long leaveOut = best[j][i];
                best[j][i + 1] = max(leaveOut, endingHere);
            }
        }
        return best[k][n];
    }
};

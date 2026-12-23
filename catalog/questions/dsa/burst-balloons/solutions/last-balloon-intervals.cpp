#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCoins(vector<int>& nums) {
        // Pad both ends with a 1. Those two balloons never burst.
        vector<long long> values;
        values.push_back(1);
        for (int x : nums) {
            values.push_back(x);
        }
        values.push_back(1);
        int size = values.size();
        // best[l][r]: the most coins from every balloon strictly between l and r, with l and r kept.
        vector<vector<long long>> best(size, vector<long long>(size, 0));
        // byRight[r][l] is best[l][r], so the column for r can be read like a row.
        vector<vector<long long>> byRight(size, vector<long long>(size, 0));
        for (int length = 2; length < size; length++) {
            for (int left = 0; left + length < size; left++) {
                int right = left + length;
                long long outer = values[left] * values[right];
                long long top = 0;
                for (int mid = left + 1; mid < right; mid++) {
                    long long before = best[left][mid];
                    long long after = byRight[right][mid];
                    long long burst = outer * values[mid];
                    long long coins = before + burst + after;
                    top = max(top, coins);
                }
                best[left][right] = top;
                byRight[right][left] = top;
            }
        }
        return (int)best[0][size - 1];
    }
};

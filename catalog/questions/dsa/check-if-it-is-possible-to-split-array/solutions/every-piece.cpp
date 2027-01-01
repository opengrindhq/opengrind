#include <vector>
using namespace std;

class Solution {
public:
    bool canSplitArray(vector<int>& nums, int m) {
        int n = nums.size();
        // works[left][right]: the piece nums[left..right] may exist and can be cut down to single values.
        vector<vector<bool>> works(n, vector<bool>(n, false));
        for (int i = 0; i < n; i++) {
            works[i][i] = true;
        }

        for (int length = 2; length <= n; length++) {
            for (int left = 0; left + length <= n; left++) {
                int right = left + length - 1;
                int pieceSum = 0;
                for (int i = left; i <= right; i++) {
                    pieceSum += nums[i];
                }
                // Only the whole list, which no cut made, may fall short of m.
                if (pieceSum < m && length < n) {
                    continue;
                }
                for (int cut = left; cut < right; cut++) {
                    if (works[left][cut] && works[cut + 1][right]) {
                        works[left][right] = true;
                        break;
                    }
                }
            }
        }
        return works[0][n - 1];
    }
};

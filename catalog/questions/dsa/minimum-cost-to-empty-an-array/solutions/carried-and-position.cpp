#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    // later[j][c + 1]: the cheapest total for the rest, when the untouched elements start at j
    // and the carried element is at index c (-1 for none).
    int minCost(vector<int>& nums) {
        int n = nums.size();
        vector<vector<int>> later(n + 4);
        for (int j = n; j >= 0; j--) {
            vector<int> row(j + 1, 0);
            int tail = n - j;
            for (int c = -1; c < j; c++) {
                int v;
                if (c < 0) {
                    if (tail == 0) {
                        v = 0;
                    } else if (tail < 3) {
                        v = 0;
                        for (int t = j; t < n; t++) v = max(v, nums[t]);
                    } else {
                        const vector<int>& r3 = later[j + 3];
                        int payFront = max(nums[j + 1], nums[j + 2]);
                        int payMiddle = max(nums[j], nums[j + 2]);
                        int payLast = max(nums[j], nums[j + 1]);
                        int leaveFront = payFront + r3[j + 1];
                        int leaveMiddle = payMiddle + r3[j + 2];
                        int leaveLast = payLast + r3[j + 3];
                        v = min({leaveFront, leaveMiddle, leaveLast});
                    }
                } else {
                    if (tail == 0) {
                        v = nums[c];
                    } else if (tail == 1) {
                        v = max(nums[c], nums[j]);
                    } else {
                        const vector<int>& r2 = later[j + 2];
                        int payFront = max(nums[j], nums[j + 1]);
                        int payMiddle = max(nums[c], nums[j + 1]);
                        int payLast = max(nums[c], nums[j]);
                        int leaveFront = payFront + r2[c + 1];
                        int leaveMiddle = payMiddle + r2[j + 1];
                        int leaveLast = payLast + r2[j + 2];
                        v = min({leaveFront, leaveMiddle, leaveLast});
                    }
                }
                row[c + 1] = v;
            }
            later[j] = row;
        }
        return later[0][0];
    }
};

#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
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
                        v = min({max(nums[j + 1], nums[j + 2]) + r3[j + 1],
                                 max(nums[j], nums[j + 2]) + r3[j + 2],
                                 max(nums[j], nums[j + 1]) + r3[j + 3]});
                    }
                } else {
                    if (tail == 0) {
                        v = nums[c];
                    } else if (tail == 1) {
                        v = max(nums[c], nums[j]);
                    } else {
                        const vector<int>& r2 = later[j + 2];
                        v = min({max(nums[c], nums[j]) + r2[j + 2],
                                 max(nums[c], nums[j + 1]) + r2[j + 1],
                                 max(nums[j], nums[j + 1]) + r2[c + 1]});
                    }
                }
                row[c + 1] = v;
            }
            later[j] = row;
        }
        return later[0][0];
    }
};

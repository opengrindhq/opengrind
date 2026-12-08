#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxOperations(vector<int>& nums) {
        int n = nums.size();
        int best = 0;
        set<int> scores = {nums[0] + nums[1], nums[n - 2] + nums[n - 1], nums[0] + nums[n - 1]};
        for (int score : scores) {
            vector<int> prev(n + 1, 0);
            for (int length = 2 + n % 2; length <= n; length += 2) {
                vector<int> cur(n + 1, 0);
                for (int left = 0; left + length <= n; left++) {
                    int right = left + length - 1;
                    int count = 0;
                    if (nums[left] + nums[left + 1] == score) count = max(count, 1 + prev[left + 2]);
                    if (nums[right - 1] + nums[right] == score) count = max(count, 1 + prev[left]);
                    if (nums[left] + nums[right] == score) count = max(count, 1 + prev[left + 1]);
                    cur[left] = count;
                }
                prev = cur;
            }
            best = max(best, prev[0]);
        }
        return best;
    }
};

#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long findScore(vector<int>& nums) {
        int n = nums.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        sort(order.begin(), order.end(), [&](int a, int b) {
            return nums[a] != nums[b] ? nums[a] < nums[b] : a < b;
        });
        vector<bool> marked(n, false);
        long long score = 0;
        for (int i : order) {
            if (marked[i]) continue;
            score += nums[i];
            for (int j = max(0, i - 1); j <= min(n - 1, i + 1); j++) {
                marked[j] = true;
            }
        }
        return score;
    }
};

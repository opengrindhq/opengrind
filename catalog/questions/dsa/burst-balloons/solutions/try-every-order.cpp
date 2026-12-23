#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCoins(vector<int>& nums) {
        return solve(nums);
    }

private:
    int solve(const vector<int>& items) {
        if (items.empty()) {
            return 0;
        }
        int size = items.size();
        int top = 0;
        for (int i = 0; i < size; i++) {
            int balloon = items[i];
            int left = i > 0 ? items[i - 1] : 1;
            int right = i + 1 < size ? items[i + 1] : 1;
            int burst = left * balloon * right;
            vector<int> rest = items;
            rest.erase(rest.begin() + i);
            int after = solve(rest);
            int total = burst + after;
            top = max(top, total);
        }
        return top;
    }
};

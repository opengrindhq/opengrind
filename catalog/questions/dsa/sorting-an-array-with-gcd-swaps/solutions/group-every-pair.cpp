#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    bool canSortWithGcdSwaps(vector<int>& nums) {
        int n = nums.size();
        // Every position starts in a group of its own, named by its index.
        vector<int> group(n);
        iota(group.begin(), group.end(), 0);
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int shared = gcd(nums[i], nums[j]);
                if (shared > 1 && group[i] != group[j]) {
                    int old = group[j], now = group[i];
                    for (int& g : group) {
                        if (g == old) g = now;
                    }
                }
            }
        }
        // order[i] is where the value that belongs at position i stands now.
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return nums[a] < nums[b]; });
        for (int pos = 0; pos < n; pos++) {
            if (group[pos] != group[order[pos]]) return false;
        }
        return true;
    }
};

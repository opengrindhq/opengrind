#include <vector>
using namespace std;

class Solution {
public:
    bool canSplitAfterRemoval(vector<int>& nums) {
        int n = nums.size();
        for (int r = 0; r < n; r++) {
            vector<int> kept(nums);
            kept.erase(kept.begin() + r);
            vector<long long> sums;  // sums[i]: the sum of the first i + 1 values kept
            long long running = 0;
            for (int value : kept) {
                running += value;
                sums.push_back(running);
            }
            long long rest = running;
            for (int size = 1; size <= n - 2; size++) {  // the first part holds this many values
                long long first = sums[size - 1];
                long long second = rest - first;
                if (first == second) return true;
            }
        }
        return false;
    }
};

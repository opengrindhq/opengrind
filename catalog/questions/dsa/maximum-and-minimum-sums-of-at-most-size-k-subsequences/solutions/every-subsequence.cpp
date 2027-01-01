#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    static const long long MOD = 1000000007LL;

    // The sum for the subsequence that ends at `last`, and for every longer one that starts with it.
    long long extend(const vector<int>& nums, int k, int last, int size, int low, int high) {
        long long share = (long long)low + high;
        if (size < k) {
            for (int nxt = last + 1; nxt < (int)nums.size(); nxt++) {
                int value = nums[nxt];
                share += extend(nums, k, nxt, size + 1, min(low, value), max(high, value));
            }
        }
        return share % MOD;
    }

public:
    int minMaxSums(vector<int>& nums, int k) {
        long long total = 0;
        for (int first = 0; first < (int)nums.size(); first++) {
            long long added = extend(nums, k, first, 1, nums[first], nums[first]);
            total = (total + added) % MOD;
        }
        return (int)total;
    }
};

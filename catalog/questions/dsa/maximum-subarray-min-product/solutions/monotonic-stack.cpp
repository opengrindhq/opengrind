#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumMinProduct(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        // prefix[p]: the sum of every value before position p.
        vector<long long> prefix(n + 1, 0);
        for (int p = 0; p < n; p++) prefix[p + 1] = prefix[p] + nums[p];

        // left[i] and right[i]: how far nums[i] stretches each way before a smaller value stops it.
        vector<int> left(n), right(n), stack;
        for (int i = 0; i < n; i++) {
            int value = nums[i];
            while (!stack.empty() && nums[stack.back()] >= value) stack.pop_back();
            int before = stack.empty() ? -1 : stack.back();
            stack.push_back(i);
            int first = before + 1;
            left[i] = first;
        }

        stack.clear();
        for (int i = n - 1; i >= 0; i--) {
            int value = nums[i];
            while (!stack.empty() && nums[stack.back()] >= value) stack.pop_back();
            int after = stack.empty() ? n : stack.back();
            stack.push_back(i);
            int last = after - 1;
            right[i] = last;
        }

        long long best = 0;
        for (int k = 0; k < n; k++) {
            long long value = nums[k];
            int start = left[k];
            int end = right[k];
            long long through = prefix[end + 1];
            long long earlier = prefix[start];
            long long total = through - earlier;
            long long product = value * total;
            best = max(best, product);
        }
        return (int)(best % MOD);
    }
};

#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    long long countNonDecreasingSubarrays(vector<int>& nums, int k) {
        int n = nums.size();
        // nextGreater[i]: first index after i holding a larger value (n if there is none).
        vector<int> nextGreater(n, n);
        vector<int> open;
        for (int i = 0; i < n; i++) {
            while (!open.empty() && nums[open.back()] < nums[i]) {
                nextGreater[open.back()] = i;
                open.pop_back();
            }
            open.push_back(i);
        }
        vector<long long> chain(n + 1, 0), prefix(n + 1, 0);
        for (int i = n - 1; i >= 0; i--)
            chain[i] = (long long)nums[i] * (nextGreater[i] - i) + chain[nextGreater[i]];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];

        long long total = 0;
        int left = 0;
        deque<int> window;
        for (int right = 0; right < n; right++) {
            while (!window.empty() && nums[window.back()] < nums[right]) window.pop_back();
            window.push_back(right);
            while (true) {
                while (window.front() < left) window.pop_front();
                int peak = window.front();
                long long highs = chain[left] - chain[peak] + (long long)nums[peak] * (right - peak + 1);
                long long cost = highs - (prefix[right + 1] - prefix[left]);
                if (cost <= k) break;
                left++;
            }
            total += right - left + 1;
        }
        return total;
    }
};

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
        // chain[i]: the running highs from i to the end, added up.
        vector<long long> chain(n + 1, 0), prefix(n + 1, 0);
        for (int i = n - 1; i >= 0; i--) {
            int stop = nextGreater[i];
            long long own = (long long)nums[i] * (stop - i);  // nums[i] stays the highest until stop
            chain[i] = own + chain[stop];
        }
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];

        long long total = 0;
        int left = 0;
        // Indices that can still be the highest, values never rising.
        deque<int> window;
        for (int right = 0; right < n; right++) {
            while (!window.empty() && nums[window.back()] < nums[right]) window.pop_back();
            window.push_back(right);
            while (true) {
                while (window.front() < left) window.pop_front();
                int peak = window.front();
                int high = nums[peak];
                long long before = chain[left] - chain[peak];  // running highs from left up to the peak
                long long flat = (long long)high * (right - peak + 1);  // from the peak on, the high stays the same
                long long values = prefix[right + 1] - prefix[left];
                long long cost = before + flat - values;
                if (cost <= k) break;
                int gone = left;  // left and every later right cost too much
                left = gone + 1;
            }
            int count = right - left + 1;  // left and every start after it
            total += count;
        }
        return total;
    }
};

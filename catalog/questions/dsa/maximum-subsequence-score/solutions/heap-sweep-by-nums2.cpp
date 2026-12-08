#include <algorithm>
#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxScore(vector<int>& nums1, vector<int>& nums2, int k) {
        int n = nums1.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        sort(order.begin(), order.end(), [&](int a, int b) { return nums2[a] > nums2[b]; });

        priority_queue<long long, vector<long long>, greater<long long>> heap;
        long long total = 0;
        long long best = 0;
        for (int i : order) {
            heap.push(nums1[i]);
            total += nums1[i];
            if ((int)heap.size() > k) {
                // Keep only the k largest nums1 values seen so far.
                total -= heap.top();
                heap.pop();
            }
            if ((int)heap.size() == k) {
                // nums2[i] is the smallest nums2 value in play, so it limits the score.
                best = max(best, total * nums2[i]);
            }
        }
        return best;
    }
};

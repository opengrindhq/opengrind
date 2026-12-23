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
            long long limit = nums2[i];
            long long value = nums1[i];
            heap.push(value);
            total += value;
            if ((int)heap.size() > k) {
                // Keep only the k largest nums1 values seen so far.
                long long dropped = heap.top();
                heap.pop();
                total -= dropped;
            }
            // Every value held has a nums2 value of at least the limit.
            long long score = total * limit;
            if ((int)heap.size() == k) {
                best = max(best, score);
            }
        }
        return best;
    }
};

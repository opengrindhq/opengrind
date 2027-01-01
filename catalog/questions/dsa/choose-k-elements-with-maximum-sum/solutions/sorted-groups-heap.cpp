#include <algorithm>
#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> findMaxSum(vector<int>& nums1, vector<int>& nums2, int k) {
        int n = nums1.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return nums1[a] < nums1[b]; });
        vector<long long> answer(n, 0);
        // The k largest nums2 values seen so far, smallest on top.
        priority_queue<long long, vector<long long>, greater<long long>> heap;
        long long total = 0;
        int pos = 0;
        while (pos < n) {
            int limit = nums1[order[pos]];
            int end = pos;
            while (end < n && nums1[order[end]] == limit) end++;
            vector<int> group(order.begin() + pos, order.begin() + end);
            // A group reads the total before adding its own values, since equal nums1 values are not smaller.
            for (int i : group) answer[i] = total;
            for (int i : group) {
                long long value = nums2[i];
                heap.push(value);
                total += value;
                if ((int)heap.size() > k) {
                    long long dropped = heap.top();
                    heap.pop();
                    total -= dropped;
                }
            }
            pos = end;
        }
        return answer;
    }
};

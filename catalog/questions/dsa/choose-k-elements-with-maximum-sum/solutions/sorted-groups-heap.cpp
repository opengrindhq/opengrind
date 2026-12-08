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
            int end = pos;
            while (end < n && nums1[order[end]] == nums1[order[pos]]) end++;
            // A group reads the total before adding its own values, since equal nums1 values are not smaller.
            for (int t = pos; t < end; t++) answer[order[t]] = total;
            for (int t = pos; t < end; t++) {
                long long value = nums2[order[t]];
                heap.push(value);
                total += value;
                if ((int)heap.size() > k) {
                    total -= heap.top();
                    heap.pop();
                }
            }
            pos = end;
        }
        return answer;
    }
};

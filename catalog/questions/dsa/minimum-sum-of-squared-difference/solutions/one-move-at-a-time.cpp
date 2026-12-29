#include <cstdlib>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    long long minSumSquareDiff(vector<int>& nums1, vector<int>& nums2, int k1, int k2) {
        priority_queue<long long> heap;  // the largest gap comes out first
        for (size_t i = 0; i < nums1.size(); i++) {
            long long gap = abs(nums1[i] - nums2[i]);
            heap.push(gap);
        }
        long long moves = (long long)k1 + k2;
        while (moves > 0 && heap.top() > 0) {
            long long top = heap.top();
            heap.pop();
            long long smaller = top - 1;
            heap.push(smaller);
            moves--;
        }
        long long total = 0;
        while (!heap.empty()) {
            long long gap = heap.top();
            heap.pop();
            total += gap * gap;
        }
        return total;
    }
};

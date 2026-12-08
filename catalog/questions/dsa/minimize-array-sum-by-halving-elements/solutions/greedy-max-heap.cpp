#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    long minSumAfterHalving(vector<int>& nums, int k) {
        priority_queue<int> pq(nums.begin(), nums.end());
        for (int i = 0; i < k; i++) {
            int largest = pq.top();
            if (largest == 0) break;
            pq.pop();
            pq.push(largest / 2);
        }
        long total = 0;
        while (!pq.empty()) {
            total += pq.top();
            pq.pop();
        }
        return total;
    }
};

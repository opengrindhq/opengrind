#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    long minSumAfterHalving(vector<int>& nums, int k) {
        priority_queue<int> heap(nums.begin(), nums.end());  // the largest element is in front
        for (int op = 0; op < k; op++) {
            int largest = heap.top();
            int half = largest / 2;
            int saved = largest - half;  // what this halving takes off the sum
            if (saved == 0) break;       // every element is 0
            heap.pop();
            heap.push(half);
        }
        long total = 0;
        while (!heap.empty()) {
            total += heap.top();
            heap.pop();
        }
        return total;
    }
};

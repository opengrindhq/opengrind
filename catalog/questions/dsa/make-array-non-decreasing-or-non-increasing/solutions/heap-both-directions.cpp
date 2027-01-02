#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    long long minOperations(vector<int>& nums) {
        long long up = cost(nums, 1);
        long long down = cost(nums, -1);
        return min(up, down);
    }

private:
    long long cost(const vector<int>& nums, int sign) {
        priority_queue<int> heap;  // kept numbers, times sign
        long long total = 0;
        for (int x : nums) {
            heap.push(sign * x);
            int top = sign * heap.top();  // largest kept number when rising, smallest when falling
            int gap = sign * (top - x);
            if (gap > 0) {
                total += gap;
                heap.pop();  // top leaves, x goes in a second time
                heap.push(sign * x);
            }
        }
        return total;
    }
};

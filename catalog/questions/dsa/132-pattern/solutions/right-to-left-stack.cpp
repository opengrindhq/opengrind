#include <climits>
#include <stack>
#include <vector>
using namespace std;

class Solution {
public:
    bool find132pattern(vector<int>& nums) {
        int bestTwo = INT_MIN;  // largest middle candidate popped so far
        stack<int> waiting;
        for (int i = (int)nums.size() - 1; i >= 0; i--) {
            if (nums[i] < bestTwo) {
                return true;
            }
            while (!waiting.empty() && waiting.top() < nums[i]) {
                bestTwo = waiting.top();
                waiting.pop();
            }
            waiting.push(nums[i]);
        }
        return false;
    }
};

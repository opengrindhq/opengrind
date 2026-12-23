#include <stack>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nextGreaterElements(vector<int>& nums) {
        int n = nums.size();
        vector<int> result(n, -1);
        stack<int> waiting;  // positions still waiting for a larger value; the smallest value is on top
        for (int step = 0; step < 2 * n; step++) {
            int i = step % n;  // the second walk reads the same positions again
            int value = nums[i];
            while (!waiting.empty() && nums[waiting.top()] < value) {
                int j = waiting.top();
                waiting.pop();
                result[j] = value;
            }
            if (step < n) {
                waiting.push(i);
            }
        }
        return result;
    }
};

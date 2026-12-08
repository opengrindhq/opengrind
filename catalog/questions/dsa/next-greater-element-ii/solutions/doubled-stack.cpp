#include <stack>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nextGreaterElements(vector<int>& nums) {
        int n = nums.size();
        vector<int> result(n, -1);
        stack<int> waiting;  // positions still waiting for a larger value
        for (int step = 0; step < 2 * n; step++) {
            int i = step % n;
            while (!waiting.empty() && nums[waiting.top()] < nums[i]) {
                result[waiting.top()] = nums[i];
                waiting.pop();
            }
            if (step < n) {
                waiting.push(i);
            }
        }
        return result;
    }
};

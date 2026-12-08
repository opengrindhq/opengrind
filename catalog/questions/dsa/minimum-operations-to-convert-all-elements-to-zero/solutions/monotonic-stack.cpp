#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        vector<int> stack;
        int ops = 0;
        for (int x : nums) {
            while (!stack.empty() && stack.back() > x) stack.pop_back();
            if (x == 0) continue;
            if (stack.empty() || stack.back() < x) {
                ops++;
                stack.push_back(x);
            }
        }
        return ops;
    }
};

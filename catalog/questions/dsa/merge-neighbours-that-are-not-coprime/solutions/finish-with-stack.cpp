#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> mergeNeighbours(vector<int>& nums) {
        vector<int> stack;
        for (int value : nums) {
            while (!stack.empty() && gcd(stack.back(), value) > 1) {
                int top = stack.back();
                stack.pop_back();
                value = top / gcd(top, value) * value;
            }
            stack.push_back(value);
        }
        return stack;
    }
};

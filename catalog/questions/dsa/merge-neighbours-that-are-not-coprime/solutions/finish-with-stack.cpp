#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> mergeNeighbours(vector<int>& nums) {
        vector<int> stack;
        for (int num : nums) {
            int value = num;
            while (!stack.empty()) {
                int top = stack.back();
                int shared = gcd(top, value);
                if (shared == 1) break;
                value = top / shared * value;
                stack.pop_back();
            }
            stack.push_back(value);
        }
        return stack;
    }
};

#include <vector>
using namespace std;

class Solution {
public:
    bool verifyPreorder(vector<int>& preorder) {
        int floor = 0;
        vector<int> stack;
        for (int value : preorder) {
            if (value < floor) return false;
            while (!stack.empty() && stack.back() < value) {
                floor = stack.back();
                stack.pop_back();
            }
            stack.push_back(value);
        }
        return true;
    }
};

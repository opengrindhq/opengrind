#include <vector>
using namespace std;

class Solution {
public:
    bool verifyPreorder(vector<int>& preorder) {
        int floor = 0;  // every later number must be bigger than this
        vector<int> stack;  // numbers whose left side can still grow, smallest on top
        for (int value : preorder) {
            if (value < floor) return false;
            while (!stack.empty() && stack.back() < value) {
                floor = stack.back();  // its left side is over
                stack.pop_back();
            }
            stack.push_back(value);
        }
        return true;
    }
};

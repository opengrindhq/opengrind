#include <vector>
using namespace std;

class Solution {
public:
    bool validateStackSequences(vector<int>& pushed, vector<int>& popped) {
        vector<int> stack;
        size_t next_pop = 0;
        for (int value : pushed) {
            stack.push_back(value);
            // Remove as soon as the top is the value the popped list wants next.
            while (!stack.empty() && stack.back() == popped[next_pop]) {
                stack.pop_back();
                next_pop++;
            }
        }
        return next_pop == popped.size();
    }
};

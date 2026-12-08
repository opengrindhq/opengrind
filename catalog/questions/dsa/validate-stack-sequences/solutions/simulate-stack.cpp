#include <vector>
using namespace std;

class Solution {
public:
    bool validateStackSequences(vector<int>& pushed, vector<int>& popped) {
        vector<int> stack;
        size_t next = 0;
        for (int value : pushed) {
            stack.push_back(value);
            // Remove as soon as the top is the value the popped list wants next.
            while (!stack.empty() && stack.back() == popped[next]) {
                stack.pop_back();
                next++;
            }
        }
        return next == popped.size();
    }
};

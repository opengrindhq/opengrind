#include <vector>
using namespace std;

class Solution {
public:
    void reverseStack(vector<int>& stack) {
        if (stack.size() <= 1) return;
        int top = stack.back();
        stack.pop_back();
        reverseStack(stack);
        insertAtBottom(stack, top);
    }

private:
    void insertAtBottom(vector<int>& stack, int value) {
        if (stack.empty()) {
            stack.push_back(value);
            return;
        }
        int above = stack.back();
        stack.pop_back();
        insertAtBottom(stack, value);
        stack.push_back(above);
    }
};

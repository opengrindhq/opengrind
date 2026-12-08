#include <vector>
using namespace std;

class Solution {
public:
    void sortStack(vector<int>& stack) {
        if (stack.empty()) return;
        int top = stack.back();
        stack.pop_back();
        sortStack(stack);
        insertSorted(stack, top);
    }

private:
    void insertSorted(vector<int>& stack, int value) {
        if (stack.empty() || stack.back() >= value) {
            stack.push_back(value);
            return;
        }
        int top = stack.back();
        stack.pop_back();
        insertSorted(stack, value);
        stack.push_back(top);
    }
};

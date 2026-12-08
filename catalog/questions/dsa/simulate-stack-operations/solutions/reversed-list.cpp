#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> simulateStackOperations(vector<int>& elements, vector<string>& operations) {
        vector<int> stack(elements.rbegin(), elements.rend());
        vector<int> popped;
        for (const string& op : operations) {
            if (op == "pop") {
                popped.push_back(stack.back());
                stack.pop_back();
            } else if (op.rfind("push ", 0) == 0) {
                stack.push_back(stoi(op.substr(5)));
            }
        }
        return popped;
    }
};

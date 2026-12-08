#include <vector>
using namespace std;

class Solution {
public:
    vector<int> deleteMiddleElement(vector<int>& stack) {
        int mid = ((int)stack.size() - 1) / 2;
        vector<int> result;
        for (int i = 0; i < (int)stack.size(); i++) {
            if (i != mid) {
                result.push_back(stack[i]);
            }
        }
        return result;
    }
};

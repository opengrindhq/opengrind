#include <vector>
using namespace std;

class Solution {
public:
    int countPops(vector<int>& strengths) {
        vector<int> stack;
        int total = 0;
        for (int value : strengths) {
            while (!stack.empty() && stack.back() <= value) {
                stack.pop_back();
                total++;
            }
            stack.push_back(value);
        }
        return total;
    }
};

#include <vector>
using namespace std;

class Solution {
public:
    vector<int> canSeePersonsCount(vector<int>& heights) {
        int n = heights.size();
        vector<int> answer(n, 0);
        vector<int> stack;
        for (int i = n - 1; i >= 0; i--) {
            int seen = 0;
            while (!stack.empty() && stack.back() < heights[i]) {
                stack.pop_back();
                seen++;
            }
            if (!stack.empty()) seen++;
            answer[i] = seen;
            stack.push_back(heights[i]);
        }
        return answer;
    }
};

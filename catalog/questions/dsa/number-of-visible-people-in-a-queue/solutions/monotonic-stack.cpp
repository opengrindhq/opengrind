#include <vector>
using namespace std;

class Solution {
public:
    vector<int> canSeePersonsCount(vector<int>& heights) {
        int n = heights.size();
        vector<int> answer(n, 0);
        vector<int> stack;  // heights that can still be seen from further left; the shortest is on top
        for (int i = n - 1; i >= 0; i--) {
            int height = heights[i];
            int seen = 0;
            while (!stack.empty() && stack.back() < height) {
                stack.pop_back();  // seen from here, and hidden behind this person from now on
                seen++;
            }
            if (!stack.empty()) seen++;  // the first taller person is seen too, and hides everyone after them
            answer[i] = seen;
            stack.push_back(height);
        }
        return answer;
    }
};

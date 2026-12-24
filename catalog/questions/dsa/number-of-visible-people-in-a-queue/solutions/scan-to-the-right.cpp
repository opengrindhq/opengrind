#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> canSeePersonsCount(vector<int>& heights) {
        int n = heights.size();
        vector<int> answer(n, 0);
        for (int i = 0; i < n; i++) {
            int seen = 0;
            int tallestBetween = 0;
            for (int j = i + 1; j < n; j++) {
                int viewer = heights[i];
                int other = heights[j];
                int shorter = min(viewer, other);
                bool visible = shorter > tallestBetween;  // everyone between must be shorter than both
                if (visible) seen++;
                tallestBetween = max(tallestBetween, other);
            }
            answer[i] = seen;
        }
        return answer;
    }
};

#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int longestShrinkingSubsequence(vector<int>& nums) {
        int top = *max_element(nums.begin(), nums.end());
        // best[v][g]: longest chain ending on value v that can take a next gap of g,
        // so its last gap is at least g. Empty: v not seen yet.
        vector<vector<int>> best(top + 1);
        int answer = 1;
        for (int w : nums) {
            // exact[g]: longest chain ending at this pick whose last gap is exactly g.
            vector<int> exact(top + 1, 0);
            for (int v = 1; v <= top; v++) {
                if (best[v].empty()) continue;
                const vector<int>& row = best[v];
                int gap = abs(w - v);
                int length = row[gap] + 1;
                exact[gap] = max(exact[gap], length);
            }
            vector<int> fresh(top + 1, 1);  // this pick alone takes any gap
            // no gap is larger than top - 1
            for (int g = top - 1; g >= 0; g--) fresh[g] = max(fresh[g + 1], exact[g]);
            if (best[w].empty()) {
                best[w] = fresh;
            } else {
                for (int g = 0; g <= top; g++) best[w][g] = max(best[w][g], fresh[g]);
            }
            int longest = best[w][0];  // every chain can take a gap of 0
            answer = max(answer, longest);
        }
        return answer;
    }
};

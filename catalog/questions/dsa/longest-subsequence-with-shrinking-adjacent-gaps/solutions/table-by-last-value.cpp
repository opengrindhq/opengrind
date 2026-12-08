#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int longestShrinkingSubsequence(vector<int>& nums) {
        const int TOP = 300;
        vector<vector<int>> best(TOP + 1);  // empty: value not seen yet
        int answer = 1;
        for (int w : nums) {
            vector<int> exact(TOP + 1, 0);
            for (int v = 1; v <= TOP; v++) {
                if (best[v].empty()) continue;
                int g = abs(w - v);
                exact[g] = max(exact[g], best[v][g] + 1);
            }
            for (int g = 0; g <= TOP; g++) answer = max(answer, exact[g]);
            vector<int> fresh(TOP + 1, 1);
            int running = 1;
            for (int g = TOP; g >= 0; g--) {
                running = max(running, exact[g]);
                fresh[g] = running;
            }
            if (best[w].empty()) {
                best[w] = fresh;
            } else {
                for (int g = 0; g <= TOP; g++) best[w][g] = max(best[w][g], fresh[g]);
            }
        }
        return answer;
    }
};

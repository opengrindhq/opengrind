#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestWellPerforming(vector<int>& hours) {
        int n = hours.size();
        // score[i] is tiring minus restful days among the first i days.
        vector<int> score(n + 1, 0);
        for (int i = 0; i < n; i++) {
            score[i + 1] = score[i] + (hours[i] > 8 ? 1 : -1);
        }
        // A start is only worth keeping if no earlier start has a lower score.
        vector<int> starts = {0};
        for (int i = 1; i <= n; i++) {
            if (score[i] < score[starts.back()]) {
                starts.push_back(i);
            }
        }
        int best = 0;
        for (int j = n; j >= 0; j--) {
            while (!starts.empty() && score[j] > score[starts.back()]) {
                best = max(best, j - starts.back());
                starts.pop_back();
            }
        }
        return best;
    }
};

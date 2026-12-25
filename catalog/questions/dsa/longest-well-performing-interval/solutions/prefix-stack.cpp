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
        // A start is only worth keeping if its score is lower than every score before it.
        vector<int> starts = {0};
        for (int i = 1; i <= n; i++) {
            if (score[i] < score[starts.back()]) {
                starts.push_back(i);
            }
        }
        int best = 0;
        // From the last end back, the first end above a start is its farthest one, so that start is done.
        for (int j = n; j >= 0; j--) {
            while (!starts.empty() && score[j] > score[starts.back()]) {
                int start = starts.back();
                starts.pop_back();
                int length = j - start;
                best = max(best, length);
            }
        }
        return best;
    }
};

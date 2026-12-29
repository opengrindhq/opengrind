#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // Prizes at positions lo through hi. None when lo is past hi.
    int count(const vector<int>& xs, int lo, int hi) {
        if (lo > hi) return 0;
        return (int)(upper_bound(xs.begin(), xs.end(), hi) - lower_bound(xs.begin(), xs.end(), lo));
    }

public:
    int maximizeWin(vector<int>& prizePositions, int k) {
        const vector<int>& xs = prizePositions;  // sorted
        vector<int> starts(xs);
        starts.erase(unique(starts.begin(), starts.end()), starts.end());
        int best = 0;
        for (int a : starts) {
            for (int b : starts) {
                int first = count(xs, a, a + k);  // at most 2 * 10^9, which fits in an int
                int second = count(xs, b, b + k);
                // The windows share the positions from the later start to the earlier end.
                int shared = count(xs, max(a, b), min(a, b) + k);
                int total = first + second - shared;
                best = max(best, total);
            }
        }
        return best;
    }
};

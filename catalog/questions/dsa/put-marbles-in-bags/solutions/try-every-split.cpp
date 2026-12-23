#include <algorithm>
#include <climits>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    long long putMarbles(vector<int>& weights, int k) {
        int n = weights.size();
        long long highest = LLONG_MIN, lowest = LLONG_MAX;
        // Every way to choose k - 1 cuts. A cut at i falls between marble i and marble i + 1.
        vector<int> cuts(k - 1);
        iota(cuts.begin(), cuts.end(), 0);
        while (true) {
            // The first marble starts a piece and the last one ends a piece.
            long long first_sum = weights[0], last_sum = weights[n - 1];
            for (int cut : cuts) {
                last_sum += weights[cut];
                first_sum += weights[cut + 1];
            }
            long long score = first_sum + last_sum;
            highest = max(highest, score);
            lowest = min(lowest, score);
            // The next choice: raise the last cut that still can move, and restart the ones after it.
            int j = k - 2;
            while (j >= 0 && cuts[j] == n - k + j) j--;
            if (j < 0) return highest - lowest;
            cuts[j]++;
            for (int m = j + 1; m < k - 1; m++) cuts[m] = cuts[m - 1] + 1;
        }
    }
};

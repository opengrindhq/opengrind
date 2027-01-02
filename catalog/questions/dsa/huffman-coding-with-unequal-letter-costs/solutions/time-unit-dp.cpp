#include <algorithm>
#include <cmath>
#include <functional>
#include <limits>
#include <vector>
using namespace std;

class Solution {
public:
    double minExpectedTime(vector<double>& probs) {
        n = probs.size();
        vector<double> p = probs;
        sort(p.begin(), p.end(), greater<double>());
        rest.assign(n + 1, 0.0);
        for (int j = n - 1; j >= 0; j--) rest[j] = rest[j + 1] + p[j];
        memo.assign((n + 1) * (n + 1) * (n + 1), -1.0);
        return round(solve(0, 1, 0) * 100000) / 100000;
    }

private:
    int n;
    vector<double> rest, memo;

    double solve(int done, int a, int b) {
        const double inf = numeric_limits<double>::infinity();
        if (a + b == 0) return done == n ? 0.0 : inf;
        int key = (done * (n + 1) + a) * (n + 1) + b;
        if (memo[key] >= 0) return memo[key];
        double best = inf;
        int room = n - done - a - b;  // each split adds one position, and n is enough
        for (int k = 0; k <= min(a, room); k++) {
            // k positions split into an A child and a B child; the other a - k become symbols.
            int finished = done + a - k;
            double waiting = rest[finished];  // everyone unfinished pays for the next unit
            int later = b + k;
            double after = solve(finished, later, k);
            best = min(best, waiting + after);
        }
        memo[key] = best;
        return best;
    }
};

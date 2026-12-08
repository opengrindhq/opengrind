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
        if (done == n && a == 0 && b == 0) return 0.0;
        if ((a == 0 && b == 0) || a + b > n - done) return inf;
        int key = (done * (n + 1) + a) * (n + 1) + b;
        if (memo[key] >= 0) return memo[key];
        double best = inf;
        for (int k = 0; k <= a; k++) {
            int leaves = a - k;
            if (done + leaves > n) continue;
            best = min(best, rest[done + leaves] + solve(done + leaves, b + k, k));
        }
        memo[key] = best;
        return best;
    }
};

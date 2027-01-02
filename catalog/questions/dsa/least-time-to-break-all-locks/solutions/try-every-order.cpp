#include <vector>
#include <algorithm>
#include <climits>
using namespace std;

class Solution {
public:
    int findMinimumTime(vector<int>& strength, int k) {
        int n = strength.size();
        broken.assign(n, false);
        order.assign(n, 0);
        factors.assign(n, 0);
        minutes.assign(n, 0);
        sums.assign(n + 1, 0);
        best = INT_MAX;
        breakNext(strength, k, 0);
        return best;
    }

private:
    vector<bool> broken;
    vector<int> order;    // order[i]: the strength of the lock broken after i others
    vector<int> factors;  // factors[i]: the sword's factor for that lock
    vector<int> minutes;  // minutes[i]: the minutes that lock takes
    vector<int> sums;     // sums[i]: the minutes spent on the first i locks
    int best;

    void breakNext(vector<int>& strength, int k, int i) {
        int n = strength.size();
        if (i == n) {
            int total = sums[n];
            best = min(best, total);
            return;
        }
        int factor = 1 + i * k;
        for (int j = 0; j < n; j++) {
            if (broken[j]) continue;
            broken[j] = true;
            order[i] = strength[j];
            factors[i] = factor;
            minutes[i] = (strength[j] + factor - 1) / factor;  // rounded up
            sums[i + 1] = sums[i] + minutes[i];
            breakNext(strength, k, i + 1);
            broken[j] = false;
        }
    }
};

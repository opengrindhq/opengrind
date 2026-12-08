#include <vector>

using namespace std;

class Solution {
public:
    double soupServings(int n) {
        // Past 4,800 ml the answer is within 10^-5 of 1, so there is no need to work it out.
        if (n >= 4800) return 1.0;
        int units = (n + 24) / 25;  // the volume in units of 25 ml, rounded up
        vector<vector<double>> memo(units + 1, vector<double>(units + 1, -1.0));
        return prob(units, units, memo);
    }

private:
    double prob(int a, int b, vector<vector<double>>& memo) {
        if (a <= 0 && b <= 0) return 0.5;  // both empty at the same time: half a win for A
        if (a <= 0) return 1.0;
        if (b <= 0) return 0.0;
        if (memo[a][b] >= 0) return memo[a][b];
        double value = 0.25 * (prob(a - 4, b, memo) + prob(a - 3, b - 1, memo) +
                               prob(a - 2, b - 2, memo) + prob(a - 1, b - 3, memo));
        memo[a][b] = value;
        return value;
    }
};

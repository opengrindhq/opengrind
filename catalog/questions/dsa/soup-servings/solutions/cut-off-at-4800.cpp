#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    double soupServings(int n) {
        // From 4,800 ml up the answer is within 10^-5 of 1, so there is no need to work it out.
        if (n >= 4800) return 1.0;
        int units = (n + 24) / 25;  // the volume in units of 25 ml, rounded up
        vector<vector<double>> memo(units + 1, vector<double>(units + 1, -1.0));
        double answer = prob(units, units, memo);
        return answer;
    }

private:
    const int servings[4][2] = {{4, 0}, {3, 1}, {2, 2}, {1, 3}};  // units of A and of B

    double prob(int a, int b, vector<vector<double>>& memo) {
        if (a == 0 && b == 0) return 0.5;  // both empty at the same time: half a win for A
        if (a == 0) return 1.0;
        if (b == 0) return 0.0;
        if (memo[a][b] >= 0) return memo[a][b];
        double total = 0;
        for (auto& serving : servings) {
            int leftA = max(a - serving[0], 0);  // a serving takes what is left, never more
            int leftB = max(b - serving[1], 0);
            double chance = prob(leftA, leftB, memo);
            total += chance;
        }
        double value = 0.25 * total;  // each serving is picked with chance one quarter
        memo[a][b] = value;
        return value;
    }
};

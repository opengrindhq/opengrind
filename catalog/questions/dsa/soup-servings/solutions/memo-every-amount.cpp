#include <algorithm>
#include <unordered_map>

using namespace std;

class Solution {
public:
    double soupServings(int n) {
        int units = (n + 24) / 25;  // the volume in units of 25 ml, rounded up
        unordered_map<long long, double> memo;
        double answer = prob(units, units, memo);
        return answer;
    }

private:
    const int servings[4][2] = {{4, 0}, {3, 1}, {2, 2}, {1, 3}};  // units of A and of B

    double prob(int a, int b, unordered_map<long long, double>& memo) {
        if (a == 0 && b == 0) return 0.5;  // both empty at the same time: half a win for A
        if (a == 0) return 1.0;
        if (b == 0) return 0.0;
        long long key = ((long long)a << 32) | b;
        auto found = memo.find(key);
        if (found != memo.end()) return found->second;
        double total = 0;
        for (auto& serving : servings) {
            int leftA = max(a - serving[0], 0);  // a serving takes what is left, never more
            int leftB = max(b - serving[1], 0);
            double chance = prob(leftA, leftB, memo);
            total += chance;
        }
        double value = 0.25 * total;  // each serving is picked with chance one quarter
        memo[key] = value;
        return value;
    }
};

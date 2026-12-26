#include <algorithm>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int minDays(int n) {
        // Every pile reached from n is n divided by some product of 2s and 3s, rounded down: a few hundred at most.
        memo = {{0, 0}, {1, 1}};
        int result = days(n);
        return result;
    }

private:
    unordered_map<int, int> memo;

    int days(int pile) {
        auto found = memo.find(pile);
        if (found != memo.end()) return found->second;
        int best = pile;  // one orange a day always works
        for (int parts = 2; parts <= 3; parts++) {
            int extra = pile % parts;  // eaten one a day, so the rest splits evenly
            int kept = pile / parts;   // what the bite leaves: a half or a third
            int after = days(kept);
            int total = extra + 1 + after;
            best = min(best, total);
        }
        memo[pile] = best;
        return best;
    }
};

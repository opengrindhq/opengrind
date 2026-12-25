#include <algorithm>
#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string stoneGameIii(vector<int>& values) {
        int first = lead(values, 0);
        if (first > 0) return "Alice";
        if (first < 0) return "Bob";
        return "Tie";
    }

private:
    // The most the player to move from pile i can finish ahead of the other.
    int lead(const vector<int>& values, int i) {
        int n = values.size();
        if (i == n) return 0;
        int best = INT_MIN;
        int gain = 0;
        for (int take = 1; take <= 3 && i + take <= n; take++) {
            gain += values[i + take - 1];
            int after = i + take;  // where the other player starts
            int theirs = lead(values, after);  // how far ahead the other player finishes on the rest
            int result = gain - theirs;
            best = max(best, result);
        }
        return best;
    }
};

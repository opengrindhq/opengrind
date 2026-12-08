#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    bool canBeValid(string s, string locked) {
        int n = s.size();
        if (n % 2 == 1) return false;
        int low = 0, high = 0;
        for (int i = 0; i < n; i++) {
            if (locked[i] == '1') {
                int step = s[i] == '(' ? 1 : -1;
                low += step;
                high += step;
            } else {
                // A free bracket can close (-1) or open (+1).
                low -= 1;
                high += 1;
            }
            if (high < 0) return false;
            // Counts below zero are not reachable, so the lowest usable count is zero.
            low = max(low, 0);
        }
        return low == 0;
    }
};

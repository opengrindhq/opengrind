#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int makeStringGood(string s) {
        int n = s.size();
        vector<int> counts(26, 0);
        for (char ch : s) counts[ch - 'a']++;
        vector<int> present;
        for (int letter = 0; letter < 26; letter++) {
            if (counts[letter] > 0) present.push_back(letter);
        }
        int k = present.size();
        const int tooMuch = 2 * n + 2;  // above any real answer
        int best = tooMuch;
        for (int f = 1; f <= n; f++) {
            // Cheapest cost so far with the last letter cleared (none left) or kept at f.
            int clearCost = 0, keepCost = tooMuch;
            int prev = 0;  // how many of the last letter s has
            for (int i = 0; i < k; i++) {
                int letter = present[i];
                int count = counts[letter];
                if (i > 0 && present[i - 1] != letter - 1) {
                    // An absent letter lies between: filling it never saves anything, and nothing is passed on over it.
                    clearCost = min(clearCost, keepCost);
                    keepCost = tooMuch;
                    prev = 0;
                }
                // Clearing costs one per occurrence, whether each is deleted or moved on.
                int newClear = min(clearCost, keepCost) + count;
                int shortBy = max(0, f - count);
                int extra = max(0, count - f);
                // A cleared letter can pass on all it had, a kept one only what it had above f.
                int fromCleared = min(prev, shortBy);
                int fromKept = min(max(0, prev - f), shortBy);
                int afterCleared = clearCost + extra + shortBy - fromCleared;
                int afterKept = keepCost + extra + shortBy - fromKept;
                int newKeep = min(afterCleared, afterKept);
                clearCost = newClear;
                keepCost = newKeep;
                prev = count;
            }
            int total = min(clearCost, keepCost);
            best = min(best, total);
        }
        return best;
    }
};

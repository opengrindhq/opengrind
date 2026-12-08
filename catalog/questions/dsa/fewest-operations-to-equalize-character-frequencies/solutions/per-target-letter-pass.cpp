#include <algorithm>
#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int makeStringGood(string s) {
        int n = s.size();
        vector<int> counts(26, 0);
        for (char ch : s) counts[ch - 'a']++;
        const int INF = 2 * n + 2;
        int best = INF;
        for (int f = 1; f <= n; f++) {
            // Cheapest cost so far with the last letter cleared or kept at f.
            int clearCost = 0, keepCost = INF, prev = 0;
            for (int i = 0; i < 26; i++) {
                int count = counts[i];
                int newClear = min(clearCost, keepCost) + count;
                int fromClear = clearCost + abs(count - f + min(prev, max(0, f - count)));
                int fromKeep = keepCost + abs(count - f + min(max(0, prev - f), max(0, f - count)));
                clearCost = newClear;
                keepCost = min(fromClear, fromKeep);
                prev = count;
            }
            best = min(best, min(clearCost, keepCost));
        }
        return best;
    }
};

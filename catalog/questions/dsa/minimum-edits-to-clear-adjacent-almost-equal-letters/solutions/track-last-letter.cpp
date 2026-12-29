#include <algorithm>
#include <climits>
#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int removeAlmostEqualCharacters(string word) {
        // best[c]: the fewest changes so far when this position ends up as the letter c.
        vector<int> best(26, 1);
        best[word[0] - 'a'] = 0;
        for (size_t i = 1; i < word.size(); i++) {
            int own = word[i] - 'a';
            vector<int> next(26);
            for (int c = 0; c < 26; c++) {
                // The letter before, p, must not clash with c. Keeping the word's own letter is free.
                int cheapest = INT_MAX;
                for (int p = 0; p < 26; p++) {
                    if (abs(p - c) > 1) cheapest = min(cheapest, best[p]);
                }
                next[c] = cheapest + (c == own ? 0 : 1);
            }
            best = next;
        }
        return *min_element(best.begin(), best.end());
    }
};

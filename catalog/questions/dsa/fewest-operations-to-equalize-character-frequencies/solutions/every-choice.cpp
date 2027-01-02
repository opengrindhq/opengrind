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
        int best = n;
        for (int f = 1; f <= n; f++) {
            vector<int> costs;
            // Bit i of choice says whether the i-th present letter is kept at f or cleared.
            for (int choice = 1; choice < (1 << k); choice++) {
                int cost = 0;
                int passed = 0;  // how many the last letter can pass on
                for (int i = 0; i < k; i++) {
                    int count = counts[present[i]];
                    if (i > 0 && present[i - 1] != present[i] - 1) passed = 0;  // not neighbours in the alphabet
                    if ((choice >> i) & 1) {
                        int shortBy = max(0, f - count);
                        int extra = max(0, count - f);
                        cost += extra + shortBy - min(passed, shortBy);
                        passed = extra;
                    } else {
                        cost += count;
                        passed = count;
                    }
                }
                costs.push_back(cost);
            }
            int cheapest = *min_element(costs.begin(), costs.end());
            best = min(best, cheapest);
        }
        return best;
    }
};

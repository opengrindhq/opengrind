#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int highestSubstringCost(string s, string chars, vector<int>& vals) {
        vector<int> custom(26, 0);
        vector<bool> listed(26, false);
        for (size_t i = 0; i < chars.size(); i++) {
            custom[chars[i] - 'a'] = vals[i];
            listed[chars[i] - 'a'] = true;
        }
        int running = 0, best = 0;
        for (char ch : s) {
            int letter = ch - 'a';
            int cost = listed[letter] ? custom[letter] : letter + 1;
            // A negative running cost would only lower the next piece, so start fresh from zero instead.
            int carried = max(running, 0);
            running = carried + cost;
            best = max(best, running);
        }
        return best;
    }
};

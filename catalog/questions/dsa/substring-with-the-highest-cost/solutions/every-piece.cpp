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
        int best = 0;  // the empty piece
        for (size_t start = 0; start < s.size(); start++) {
            int total = 0;
            for (size_t end = start; end < s.size(); end++) {
                int letter = s[end] - 'a';
                int cost = listed[letter] ? custom[letter] : letter + 1;
                total += cost;  // the piece from start to end
                best = max(best, total);
            }
        }
        return best;
    }
};

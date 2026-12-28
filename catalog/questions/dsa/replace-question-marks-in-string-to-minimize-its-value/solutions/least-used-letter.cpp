#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string minimizeStringValue(string s) {
        vector<int> counts(26, 0);
        for (char ch : s) {
            if (ch != '?') counts[ch - 'a']++;
        }
        vector<char> chosen;
        for (char ch : s) {
            if (ch != '?') continue;
            // Strict comparison keeps the smallest letter on a tie.
            int letter = 0;
            for (int i = 1; i < 26; i++) {
                if (counts[i] < counts[letter]) letter = i;
            }
            int copies = counts[letter];  // one more of this letter costs `copies`
            counts[letter] = copies + 1;
            char pick = char('a' + letter);
            chosen.push_back(pick);
        }
        // Sorted picks, placed in order, give the smallest string with these letter counts.
        vector<char> fill = chosen;
        sort(fill.begin(), fill.end());
        string out = s;
        size_t used = 0;
        for (size_t i = 0; i < s.size(); i++) {
            if (s[i] == '?') out[i] = fill[used++];
        }
        return out;
    }
};

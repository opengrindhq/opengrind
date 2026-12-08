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
        vector<int> chosen;
        for (char ch : s) {
            if (ch != '?') continue;
            // Strict comparison keeps the smallest letter on a tie.
            int best = 0;
            for (int i = 1; i < 26; i++) {
                if (counts[i] < counts[best]) best = i;
            }
            chosen.push_back(best);
            counts[best]++;
        }
        sort(chosen.begin(), chosen.end());
        string out = s;
        size_t next = 0;
        for (size_t i = 0; i < s.size(); i++) {
            if (s[i] == '?') out[i] = char('a' + chosen[next++]);
        }
        return out;
    }
};

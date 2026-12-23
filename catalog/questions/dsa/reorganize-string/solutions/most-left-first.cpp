#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string reorganizeString(string s) {
        vector<int> counts(26, 0);  // how many copies of each letter are left
        for (char c : s) {
            counts[c - 'a']++;
        }
        string out;
        while (out.size() < s.size()) {
            int last = out.empty() ? -1 : out.back() - 'a';
            int best = -1;
            for (int letter = 0; letter < 26; letter++) {
                if (letter == last || counts[letter] == 0) {
                    continue;
                }
                if (best == -1 || counts[letter] > counts[best]) {
                    best = letter;
                }
            }
            if (best == -1) {
                return "";  // only copies of the last letter are left
            }
            out.push_back((char)('a' + best));
            counts[best]--;
        }
        return out;
    }
};

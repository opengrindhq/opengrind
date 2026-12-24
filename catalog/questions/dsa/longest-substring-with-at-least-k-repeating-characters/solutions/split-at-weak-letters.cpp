#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestSubstring(string s, int k) {
        int counts[26] = {0};
        for (char ch : s) counts[ch - 'a']++;
        for (int i = 0; i < 26; i++) {
            if (counts[i] > 0 && counts[i] < k) {
                // No valid substring can contain this letter, so cut the string at every copy of it.
                char weak = 'a' + i;
                int best = 0;
                string piece;
                for (char ch : s) {
                    if (ch == weak) {
                        best = max(best, longestSubstring(piece, k));
                        piece.clear();
                    } else {
                        piece += ch;
                    }
                }
                return max(best, longestSubstring(piece, k));
            }
        }
        return (int)s.size();
    }
};

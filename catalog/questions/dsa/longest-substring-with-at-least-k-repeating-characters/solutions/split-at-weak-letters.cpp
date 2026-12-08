#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestSubstring(string s, int k) {
        int counts[26] = {0};
        for (char c : s) counts[c - 'a']++;
        for (int i = 0; i < 26; i++) {
            if (counts[i] > 0 && counts[i] < k) {
                char bad = 'a' + i;
                int best = 0;
                string piece;
                for (char c : s) {
                    if (c == bad) {
                        best = max(best, longestSubstring(piece, k));
                        piece.clear();
                    } else {
                        piece += c;
                    }
                }
                return max(best, longestSubstring(piece, k));
            }
        }
        return (int)s.size();
    }
};

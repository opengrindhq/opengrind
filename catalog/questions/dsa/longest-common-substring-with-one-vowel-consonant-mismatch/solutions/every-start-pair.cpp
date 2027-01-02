#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestNearMatch(string s, string t) {
        int n = (int)s.size(), m = (int)t.size();
        int best = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int differ = 0;  // positions that differ so far, walking right from s[i] and t[j]
                int length = 0;  // letters matched from this pair of starts
                while (i + length < n && j + length < m) {
                    int a = i + length, b = j + length;  // the two positions compared now
                    bool hard = isVowel(s[a]) != isVowel(t[b]);  // a vowel against a consonant
                    if (s[a] != t[b]) differ++;
                    if (hard || differ == 2) break;
                    length++;
                }
                best = max(best, length);
            }
        }
        return best;
    }

private:
    bool isVowel(char c) {
        return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
    }
};

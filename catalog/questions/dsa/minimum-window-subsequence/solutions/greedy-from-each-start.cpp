#include <string>
using namespace std;

class Solution {
public:
    string minWindowSubsequence(string s1, string s2) {
        int n = s1.size(), m = s2.size();
        int shortest = -1, begin = -1;  // length and start of the best piece, or -1 if none yet
        for (int start = 0; start < n; start++) {
            if (s1[start] != s2[0]) continue;
            int j = 0;  // how many letters of s2 are matched
            for (int k = start; k < n; k++) {
                if (s1[k] != s2[j]) continue;
                j++;
                if (j == m) {
                    int length = k - start + 1;
                    // Starts only move right, so on a tie the piece we have is the leftmost.
                    if (shortest < 0 || length < shortest) {
                        shortest = length;
                        begin = start;
                    }
                    break;
                }
            }
        }
        return shortest < 0 ? "" : s1.substr(begin, shortest);
    }
};

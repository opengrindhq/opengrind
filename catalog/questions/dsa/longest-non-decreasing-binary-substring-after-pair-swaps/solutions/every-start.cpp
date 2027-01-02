#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestSortedSubstring(string s) {
        int n = s.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            string built = "";  // the longest run that begins at start
            int i = start;  // the first position not in the run yet
            while (i < n) {
                bool hasOne = !built.empty() && built.back() == '1';
                bool mixed = s[i] != s[i ^ 1];  // i ^ 1 is the other position of the pair
                if (mixed && i % 2 == 1) {  // only at the start: begin with the pair's 0
                    built += '0';
                    i += 1;
                } else if (mixed && hasOne) {  // its 1 fits, its 0 doesn't
                    built += '1';
                    i += 1;
                    break;
                } else if (mixed) {
                    built += "01";
                    i += 2;
                } else if (hasOne && s[i] == '0') {
                    break;
                } else {
                    built += s[i];
                    i += 1;
                }
            }
            int length = built.size();
            best = max(best, length);
        }
        return best;
    }
};

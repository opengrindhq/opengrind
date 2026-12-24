#include <string>
using namespace std;

class Solution {
public:
    string reverseWords(string s) {
        string chars = s;
        int n = (int)chars.size();
        int start = 0;
        for (int i = 0; i <= n; i++) {
            // A space ends a word, and so does the end of the line.
            if (i == n || chars[i] == ' ') {
                int end = i - 1;
                int lo = start, hi = end;
                while (lo < hi) {
                    char first = chars[lo], last = chars[hi];
                    chars[lo] = last;
                    chars[hi] = first;
                    lo++;
                    hi--;
                }
                start = i + 1;
            }
        }
        return chars;
    }
};

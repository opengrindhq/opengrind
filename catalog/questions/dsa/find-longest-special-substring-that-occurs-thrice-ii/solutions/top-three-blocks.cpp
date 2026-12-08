#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maximumLength(string s) {
        // For each letter, the three longest blocks seen so far, longest first.
        int top[26][3] = {};
        int n = (int)s.size();
        for (int i = 0; i < n;) {
            int j = i;
            while (j < n && s[j] == s[i]) j++;
            int len = j - i;
            int *t = top[s[i] - 'a'];
            for (int p = 0; p < 3; p++) {
                if (len > t[p]) {
                    swap(len, t[p]);
                }
            }
            i = j;
        }
        int best = -1;
        for (int c = 0; c < 26; c++) {
            int a = top[c][0], b = top[c][1], d = top[c][2];
            int candidates[3] = {a - 2, min(a - 1, b), d};
            for (int k : candidates) {
                if (k >= 1) best = max(best, k);
            }
        }
        return best;
    }
};

#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string makeAntiPalindrome(string s) {
        int n = s.size(), m = n / 2;
        vector<int> cnt(26, 0);
        for (char ch : s) cnt[ch - 'a']++;
        for (int c : cnt) if (c > m) return "-1";
        sort(s.begin(), s.end());
        string left = s.substr(0, m);
        vector<int> rem = cnt, half(26, 0);
        for (char ch : left) { rem[ch - 'a']--; half[ch - 'a']++; }
        vector<int> right(m, 0);
        for (int p = m - 1; p >= 0; p--) {
            int forbid = left[p] - 'a';
            vector<int> viol;
            for (int d = 0; d < 26; d++) if (rem[d] + half[d] > p) viol.push_back(d);
            for (int c = 0; c < 26; c++) {
                if (rem[c] == 0 || c == forbid) continue;
                bool ok = true;
                for (int d : viol) if (d != c && d != forbid) ok = false;
                if (ok) { rem[c]--; half[forbid]--; right[p] = c; break; }
            }
        }
        string t = left;
        for (int p = m - 1; p >= 0; p--) t += char('a' + right[p]);
        return t;
    }
};

#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    bool oneEditDistance(string s, string t) {
        int n = s.size(), m = t.size();
        if (n - m > 1 || m - n > 1) return false;
        if (n > m) {
            swap(s, t);
            swap(n, m);
        }
        int i = 0;
        while (i < n) {
            char a = s[i], b = t[i];
            if (a != b) break;
            i++;
        }
        // s is a prefix of t: one edit only if t has one extra character at the end.
        if (i == n) return m == n + 1;
        // Same length: skip the mismatch in both. Otherwise skip it in the longer string only.
        int ps = (n == m) ? i + 1 : i;
        for (int pt = i + 1; ps < n; ps++, pt++) {
            char c = s[ps], d = t[pt];
            if (c != d) return false;
        }
        return true;
    }
};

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
        while (i < n && s[i] == t[i]) i++;
        if (i == n) return m == n + 1;
        int ps = (n == m) ? i + 1 : i;
        for (int pt = i + 1; ps < n; ps++, pt++) {
            if (s[ps] != t[pt]) return false;
        }
        return true;
    }
};

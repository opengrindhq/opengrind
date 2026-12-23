#include <string>
using namespace std;

class Solution {
public:
    int numDistinct(string s, string t) {
        this->s = s;
        this->t = t;
        return count(0, 0);
    }

private:
    string s, t;

    // From letter i of s on, with j letters of t already picked: how many ways finish t?
    int count(int i, int j) {
        int n = (int)s.size(), m = (int)t.size();
        if (j == m) return 1;
        if (n - i < m - j) return 0;
        string choice = "skip";
        int skip = count(i + 1, j);
        int use = 0;
        if (s[i] == t[j]) {
            choice = "use";
            use = count(i + 1, j + 1);
        }
        int ways = skip + use;
        return ways;
    }
};

#include <string>
using namespace std;

class Solution {
public:
    int longestPalindrome(string s, string t) {
        // Every piece of s, the empty one included, is joined with every piece of t, the empty one included.
        int best = 0;
        int n = s.size(), m = t.size();
        for (int i = 0; i <= n; i++) {
            for (int j = i; j <= n; j++) {
                string first = s.substr(i, j - i);
                for (int k = 0; k <= m; k++) {
                    for (int l = k; l <= m; l++) {
                        string word = first + t.substr(k, l - k);
                        if ((int)word.size() > best && isPalindrome(word)) best = word.size();
                    }
                }
            }
        }
        return best;
    }

private:
    static bool isPalindrome(const string& w) {
        for (int a = 0, b = (int)w.size() - 1; a < b; a++, b--) {
            if (w[a] != w[b]) return false;
        }
        return true;
    }
};

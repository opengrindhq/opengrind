#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkPartitioning(string s) {
        int n = s.size();
        vector<bool> prefixOk(n), suffixOk(n);
        for (int i = 0; i < n; i++) {
            prefixOk[i] = isPalindrome(s, 0, i);
            suffixOk[i] = isPalindrome(s, i, n - 1);
        }
        for (int center = 0; center < n; center++) {
            // The middle piece grows from the letter at center, then from the gap after it.
            for (int extra = 0; extra < 2; extra++) {
                int left = center, right = center + extra;
                while (left >= 0 && right < n && s[left] == s[right]) {
                    int before = left - 1, after = right + 1;
                    if (before >= 0 && after < n) {  // room for a first and a last piece
                        if (prefixOk[before] && suffixOk[after]) {
                            return true;
                        }
                    }
                    left = before;
                    right = after;
                }
            }
        }
        return false;
    }

private:
    bool isPalindrome(const string& s, int l, int r) {
        while (l < r) {
            if (s[l++] != s[r--]) {
                return false;
            }
        }
        return true;
    }
};

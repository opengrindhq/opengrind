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
            for (int extra = 0; extra < 2; extra++) {
                int left = center, right = center + extra;
                while (left >= 0 && right < n && s[left] == s[right]) {
                    if (left >= 1 && prefixOk[left - 1] && right + 1 < n && suffixOk[right + 1]) {
                        return true;
                    }
                    left--;
                    right++;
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

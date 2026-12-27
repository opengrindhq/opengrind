#include <string>
using namespace std;

class Solution {
public:
    bool checkPartitioning(string s) {
        int n = s.size();
        for (int i = 1; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                // Cut before i and before j.
                bool firstOk = isPalindrome(s, 0, i - 1);
                bool middleOk = firstOk && isPalindrome(s, i, j - 1);
                bool allOk = middleOk && isPalindrome(s, j, n - 1);
                if (allOk) {
                    return true;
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

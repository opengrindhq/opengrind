#include <string>
using namespace std;

class Solution {
public:
    bool hasSpecialSubstring(string s, int k) {
        int n = s.size();
        int start = 0;
        for (int i = 1; i <= n; i++) {
            if (i == n || s[i] != s[start]) {
                int length = i - start;
                if (length == k) {
                    return true;
                }
                start = i;
            }
        }
        return false;
    }
};

#include <string>
using namespace std;

class Solution {
public:
    bool hasSpecialSubstring(string s, int k) {
        int n = s.size();
        for (int start = 0; start + k <= n; start++) {
            int end = start + k - 1;
            int same = 0;
            for (int i = start; i <= end; i++) {
                if (s[i] == s[start]) {
                    same++;
                }
            }
            char before = start > 0 ? s[start - 1] : ' ';
            char after = end + 1 < n ? s[end + 1] : ' ';
            if (same == k && before != s[start] && after != s[start]) {
                return true;
            }
        }
        return false;
    }
};

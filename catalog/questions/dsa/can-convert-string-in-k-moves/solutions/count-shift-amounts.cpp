#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool canConvertString(string s, string t, int k) {
        if (s.size() != t.size()) return false;
        vector<long long> needed(26, 0);
        for (size_t i = 0; i < s.size(); i++) {
            int d = ((t[i] - s[i]) % 26 + 26) % 26;
            if (d != 0) needed[d]++;
        }
        for (int d = 1; d < 26; d++) {
            long long usable = k >= d ? (long long)(k - d) / 26 + 1 : 0;
            if (needed[d] > usable) return false;
        }
        return true;
    }
};

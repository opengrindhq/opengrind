#include <string>
using namespace std;

class Solution {
public:
    string findValidPair(string s) {
        int counts[10] = {0};
        for (char c : s) counts[c - '0']++;
        for (size_t i = 0; i + 1 < s.size(); i++) {
            int a = s[i] - '0', b = s[i + 1] - '0';
            if (a != b && counts[a] == a && counts[b] == b) return s.substr(i, 2);
        }
        return "";
    }
};

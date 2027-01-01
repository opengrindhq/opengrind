#include <string>
using namespace std;

class Solution {
public:
    string findValidPair(string s) {
        int counts[10] = {0};  // counts[d] is how many times the digit d is in s
        for (char c : s) {
            int digit = c - '0';
            counts[digit]++;
        }
        for (size_t i = 0; i + 1 < s.size(); i++) {
            string pair = s.substr(i, 2);
            int a = pair[0] - '0', b = pair[1] - '0';
            if (a != b && counts[a] == a && counts[b] == b) return pair;
        }
        return "";
    }
};

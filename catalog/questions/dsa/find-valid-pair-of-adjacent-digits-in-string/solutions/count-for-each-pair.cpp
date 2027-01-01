#include <string>
using namespace std;

class Solution {
public:
    string findValidPair(string s) {
        for (size_t i = 0; i + 1 < s.size(); i++) {
            string pair = s.substr(i, 2);
            int a = pair[0] - '0', b = pair[1] - '0';
            int countA = 0, countB = 0;
            for (char c : s) {  // read the whole string again for this pair
                int digit = c - '0';
                if (digit == a) countA++;
                if (digit == b) countB++;
            }
            if (a != b && countA == a && countB == b) return pair;
        }
        return "";
    }
};

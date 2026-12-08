#include <string>
using namespace std;

class Solution {
public:
    int evaluateBinaryExpression(string s) {
        int result = s[0] - '0';
        for (size_t i = 1; i + 1 < s.size(); i += 2) {
            int bit = s[i + 1] - '0';
            char op = s[i];
            if (op == 'A') result &= bit;
            else if (op == 'B') result |= bit;
            else result ^= bit;
        }
        return result;
    }
};

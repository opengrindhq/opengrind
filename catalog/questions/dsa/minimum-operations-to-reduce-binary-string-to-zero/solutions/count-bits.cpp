#include <string>
using namespace std;

class Solution {
public:
    int minOperations(string s) {
        size_t found = s.find('1');  // the digits before it are leading zeros
        if (found == string::npos) return 0;
        int first = (int)found;
        int ones = 0;
        int halvings = 0;
        for (int i = first; i < (int)s.size(); i++) {
            char digit = s[i];
            if (digit == '1') ones++;  // cleared by one subtraction
            halvings = i - first;  // every digit after the first 1 is halved away
        }
        return ones + halvings;
    }
};

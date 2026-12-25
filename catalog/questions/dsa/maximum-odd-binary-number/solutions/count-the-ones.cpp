#include <string>
using namespace std;

class Solution {
public:
    string maximumOddBinaryNumber(string s) {
        int ones = 0;
        for (char bit : s) {
            if (bit == '1') ones++;
        }
        int zeros = (int)s.size() - ones;
        // One 1 must close the number to keep it odd. The rest of the 1s lead, then the zeros.
        string answer = string(ones - 1, '1') + string(zeros, '0') + "1";
        return answer;
    }
};

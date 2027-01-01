#include <string>
using namespace std;

class Solution {
public:
    string maximumBinaryString(string binary) {
        int firstZero = -1;
        int zeros = 0;
        int lone = -1;
        for (int i = 0; i < (int)binary.size(); i++) {
            if (binary[i] == '0') {
                if (firstZero == -1) {
                    firstZero = i;
                }
                zeros++;
                // Every zero so far but one can become a one. The one left over ends at this index.
                lone = firstZero + zeros - 1;
            }
        }
        if (firstZero == -1) {
            return binary;
        }
        string answer(binary.size(), '1');
        answer[lone] = '0';
        return answer;
    }
};

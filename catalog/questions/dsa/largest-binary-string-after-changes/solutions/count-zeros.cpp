#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string maximumBinaryString(string binary) {
        size_t firstZero = binary.find('0');
        if (firstZero == string::npos) {
            return binary;
        }
        size_t zeros = count(binary.begin(), binary.end(), '0');
        size_t lone = firstZero + zeros - 1;
        string answer(binary.size(), '1');
        answer[lone] = '0';
        return answer;
    }
};

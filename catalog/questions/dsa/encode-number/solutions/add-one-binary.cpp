#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string encodeNumber(int num) {
        long long v = (long long)num + 1;
        string bits;
        while (v > 1) {
            bits += char('0' + v % 2);
            v /= 2;
        }
        reverse(bits.begin(), bits.end());
        return bits;
    }
};

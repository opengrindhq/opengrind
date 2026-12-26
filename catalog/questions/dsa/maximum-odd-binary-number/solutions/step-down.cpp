#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string maximumOddBinaryNumber(string s) {
        int n = s.size();
        int ones = std::count(s.begin(), s.end(), '1');
        string bits(n, '1');  // the largest number with n bits, and it is odd
        while (true) {
            int count = std::count(bits.begin(), bits.end(), '1');
            if (count == ones) return bits;
            // Step down to the next odd number: the last bit stays 1, and the bits before it go down by one.
            int i = n - 2;
            while (bits[i] == '0') {
                bits[i] = '1';
                i--;
            }
            bits[i] = '0';
        }
    }
};

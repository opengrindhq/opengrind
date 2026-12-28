#include <algorithm>
#include <cmath>
#include <string>
using namespace std;

class Solution {
public:
    long long smallestNumber(long long num) {
        if (num == 0) return 0;
        string written = to_string(num < 0 ? -num : num);
        string digits = written;
        sort(digits.begin(), digits.end());
        if (num < 0) {
            // The bigger the size of a negative number, the smaller its value.
            reverse(digits.begin(), digits.end());
        } else {
            size_t first = 0;
            char lead = digits[first];
            while (lead == '0') {  // a zero can't lead
                first++;
                lead = digits[first];
            }
            digits = lead + digits.substr(0, first) + digits.substr(first + 1);
        }
        long long size = 0;
        long long place = llround(pow(10, digits.size() - 1));
        for (char digit : digits) {
            long long worth = (digit - '0') * place;
            size += worth;
            place /= 10;
        }
        return num < 0 ? -size : size;
    }
};

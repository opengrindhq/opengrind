#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    long long smallestNumber(long long num) {
        if (num == 0) return 0;
        string digits = to_string(num < 0 ? -num : num);
        sort(digits.begin(), digits.end());
        if (num < 0) {
            // The bigger the size of a negative number, the smaller its value.
            reverse(digits.begin(), digits.end());
            return -stoll(digits);
        }
        size_t first = digits.find_first_not_of('0');
        char lead = digits[first];
        digits.erase(first, 1);
        return stoll(string(1, lead) + digits);
    }
};

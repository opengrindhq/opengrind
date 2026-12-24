#include <algorithm>
#include <cstdint>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> plusOne(vector<int>& digits) {
        // C++ has no integer type this long, so the number is kept in 32-bit parts, smallest part first.
        vector<uint32_t> number;
        for (int digit : digits) {
            timesPlus(number, 10, digit);
        }
        timesPlus(number, 1, 1);
        vector<int> result;
        while (!number.empty()) {
            result.push_back(divideByTen(number));
        }
        reverse(result.begin(), result.end());
        return result;
    }

private:
    // number = number * factor + extra
    void timesPlus(vector<uint32_t>& number, uint64_t factor, uint64_t extra) {
        for (uint32_t& part : number) {
            uint64_t value = part * factor + extra;
            part = (uint32_t)value;
            extra = value >> 32;
        }
        if (extra > 0) {
            number.push_back((uint32_t)extra);
        }
    }

    // number = number / 10, and returns the remainder: the last digit
    int divideByTen(vector<uint32_t>& number) {
        uint64_t remainder = 0;
        for (int k = (int)number.size() - 1; k >= 0; k--) {
            uint64_t value = (remainder << 32) | number[k];
            number[k] = (uint32_t)(value / 10);
            remainder = value % 10;
        }
        if (number.back() == 0) {
            number.pop_back();
        }
        return (int)remainder;
    }
};

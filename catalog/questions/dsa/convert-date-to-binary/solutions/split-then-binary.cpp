#include <string>
using namespace std;

class Solution {
public:
    string toBinary(int value) {
        string bits;
        while (value > 0) {
            bits.insert(bits.begin(), char('0' + (value & 1)));
            value >>= 1;
        }
        return bits;
    }

    string convertDateToBinary(string date) {
        int year = stoi(date.substr(0, 4));
        int month = stoi(date.substr(5, 2));
        int day = stoi(date.substr(8, 2));
        return toBinary(year) + "-" + toBinary(month) + "-" + toBinary(day);
    }
};

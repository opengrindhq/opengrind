#include <string>
using namespace std;

class Solution {
public:
    int minMaxDifference(int num) {
        string digits = to_string(num);
        char growing = 0;
        for (char ch : digits) {
            if (ch != '9') {
                growing = ch;
                break;
            }
        }
        int largest = num;
        if (growing != 0) {
            string up = digits;
            for (char& ch : up) {
                if (ch == growing) ch = '9';
            }
            largest = stoi(up);
        }
        string down = digits;
        for (char& ch : down) {
            if (ch == digits[0]) ch = '0';
        }
        int smallest = stoi(down);
        return largest - smallest;
    }
};

#include <string>
using namespace std;

class Solution {
public:
    bool isStrobogrammatic(string num) {
        int lo = 0, hi = (int)num.size() - 1;
        while (lo <= hi) {
            char digit = num[lo], opposite = num[hi];
            char partner = turn(digit); // '?' when the digit can't be turned
            if (partner != opposite) return false;
            lo++;
            hi--;
        }
        return true;
    }

private:
    char turn(char c) {
        switch (c) {
            case '0': return '0';
            case '1': return '1';
            case '6': return '9';
            case '8': return '8';
            case '9': return '6';
        }
        return '?';
    }
};

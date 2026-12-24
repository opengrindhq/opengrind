#include <string>
using namespace std;

class Solution {
public:
    bool isStrobogrammatic(string num) {
        string turned;
        for (int i = (int)num.size() - 1; i >= 0; i--) {
            char digit = num[i];
            char partner = turn(digit);
            if (partner == '?') return false; // this digit can't be turned
            turned.push_back(partner);
        }
        return turned == num;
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

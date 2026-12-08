#include <string>
using namespace std;

class Solution {
public:
    int balancedStringSplit(string s) {
        int pieces = 0, difference = 0;
        for (char ch : s) {
            difference += ch == 'L' ? 1 : -1;
            if (difference == 0) pieces++;
        }
        return pieces;
    }
};

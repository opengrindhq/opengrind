#include <string>
using namespace std;

class Solution {
public:
    long long minimumSteps(string s) {
        long long blacks = 0, steps = 0;
        for (char ball : s) {
            if (ball == '1') blacks++;
            else steps += blacks;
        }
        return steps;
    }
};

#include <string>
using namespace std;

class Solution {
public:
    string removeDigit(string number, char digit) {
        string best;
        for (int i = 0; i < (int)number.size(); i++) {
            if (number[i] == digit) {
                string candidate = number.substr(0, i) + number.substr(i + 1);
                if (best.empty() || candidate > best) {
                    best = candidate;
                }
            }
        }
        return best;
    }
};

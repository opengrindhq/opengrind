#include <string>
using namespace std;

class Solution {
public:
    int digitComplement(int n) {
        string text = to_string(n);
        string newDigits;
        for (char ch : text) {
            int digit = ch - '0';
            int mapped = 9 - digit;
            newDigits += to_string(mapped);
        }
        return stoi(newDigits);
    }
};

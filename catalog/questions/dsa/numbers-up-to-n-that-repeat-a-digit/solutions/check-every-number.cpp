#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int numDupDigitsAtMostN(int n) {
        int repeats = 0;
        for (int number = 1; number <= n; number++) {
            string digits = to_string(number);
            unordered_set<char> seen(digits.begin(), digits.end());
            if (seen.size() < digits.size()) {
                repeats++;
                int repeat = number;  // a digit is there twice: this number counts
            }
        }
        return repeats;
    }
};

#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isBalanced(string num) {
        vector<int> evenDigits;
        vector<int> oddDigits;
        for (int position = 0; position < (int)num.size(); position++) {
            int digit = num[position] - '0';
            if (position % 2 == 0) {
                evenDigits.push_back(digit);
            } else {
                oddDigits.push_back(digit);
            }
        }
        int evenTotal = accumulate(evenDigits.begin(), evenDigits.end(), 0);
        int oddTotal = accumulate(oddDigits.begin(), oddDigits.end(), 0);
        return evenTotal == oddTotal;
    }
};

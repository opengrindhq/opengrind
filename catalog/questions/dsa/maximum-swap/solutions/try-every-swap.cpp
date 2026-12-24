#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maximumSwap(int num) {
        string digits = to_string(num);
        int best = num;
        for (int i = 0; i < (int)digits.size(); i++) {
            for (int j = i + 1; j < (int)digits.size(); j++) {
                swap(digits[i], digits[j]);
                int made = stoi(digits);
                best = max(best, made);
                swap(digits[i], digits[j]);  // put them back for the next pair
            }
        }
        return best;
    }
};

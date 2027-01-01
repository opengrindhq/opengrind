#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int splitNum(int num) {
        // Smallest digit first, so each group of digits reads as the smallest number it can make.
        string digits = to_string(num);
        sort(digits.begin(), digits.end());
        int count = digits.size();
        // The smallest sum is never more than num itself.
        int best = num;
        // Bit i of mask says whether digit i goes to first. The last digit always goes to second.
        for (int mask = 1; mask < (1 << (count - 1)); mask++) {
            string first, second;
            for (int i = 0; i < count; i++) {
                if ((mask >> i) & 1) {
                    first += digits[i];
                } else {
                    second += digits[i];
                }
            }
            int total = stoi(first) + stoi(second);
            best = min(best, total);
        }
        return best;
    }
};

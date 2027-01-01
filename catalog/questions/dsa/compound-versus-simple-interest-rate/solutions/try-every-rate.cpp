#include <cmath>
using namespace std;

class Solution {
public:
    int findRate(int principal, int difference) {
        for (int rate = 1; rate <= 100; rate++) {
            // Simple interest charges this much in both years.
            double firstYear = (double) principal * rate / 100;
            // Compound interest charges its second year on the larger amount.
            double secondYear = (principal + firstYear) * rate / 100;
            double extra = secondYear - firstYear;
            // The extra has at most 4 decimals, so a real miss is at least 0.0001.
            if (fabs(extra - difference) < 0.00005) {
                return rate;
            }
        }
        return -1;
    }
};

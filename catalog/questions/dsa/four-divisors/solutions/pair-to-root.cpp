#include <vector>
using namespace std;

class Solution {
public:
    int sumFourDivisors(vector<int>& nums) {
        int total = 0;
        for (int value : nums) {
            int divisorCount = 0;
            int divisorSum = 0;
            for (int low = 1; low * low <= value; low++) {
                int remainder = value % low;
                if (remainder == 0) {
                    int high = value / low;
                    divisorCount++;
                    divisorSum += low;
                    if (high != low) {
                        divisorCount++;
                        divisorSum += high;
                    }
                }
            }
            if (divisorCount == 4) total += divisorSum;
        }
        return total;
    }
};

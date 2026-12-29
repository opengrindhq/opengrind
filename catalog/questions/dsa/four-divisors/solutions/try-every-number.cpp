#include <vector>
using namespace std;

class Solution {
public:
    int sumFourDivisors(vector<int>& nums) {
        int total = 0;
        for (int value : nums) {
            vector<int> divisors;
            for (int d = 1; d <= value; d++) {
                if (value % d == 0) divisors.push_back(d);
            }
            int divisorSum = 0;
            for (int d : divisors) divisorSum += d;
            if (divisors.size() == 4) total += divisorSum;
        }
        return total;
    }
};

#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int sumFourDivisors(vector<int>& nums) {
        int limit = *max_element(nums.begin(), nums.end());
        vector<int> divisorCount(limit + 1, 0), divisorSum(limit + 1, 0);
        for (int d = 1; d <= limit; d++) {
            for (int multiple = d; multiple <= limit; multiple += d) {
                divisorCount[multiple]++;
                divisorSum[multiple] += d;
            }
        }
        int total = 0;
        for (int value : nums) {
            if (divisorCount[value] == 4) total += divisorSum[value];
        }
        return total;
    }
};

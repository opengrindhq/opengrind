#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int sumFourDivisors(vector<int>& nums) {
        int limit = *max_element(nums.begin(), nums.end());
        vector<int> count(limit + 1, 0), sum(limit + 1, 0);
        for (int d = 1; d <= limit; d++) {
            for (int multiple = d; multiple <= limit; multiple += d) {
                count[multiple]++;
                sum[multiple] += d;
            }
        }
        int total = 0;
        for (int value : nums) {
            if (count[value] == 4) total += sum[value];
        }
        return total;
    }
};

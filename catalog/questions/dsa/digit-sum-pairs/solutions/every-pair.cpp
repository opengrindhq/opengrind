#include <vector>
using namespace std;

class Solution {
public:
    long long countEqualDigitSumPairs(vector<int>& nums) {
        vector<int> sums;
        for (int number : nums) {
            sums.push_back(addDigits(number));
        }
        int n = nums.size();
        long long pairs = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                if (sums[i] == sums[j]) {
                    pairs += 1;
                }
            }
        }
        return pairs > 0 ? pairs : -1;
    }

private:
    int addDigits(int number) {
        int total = 0;
        int rest = number;
        while (rest > 0) {
            total += rest % 10;
            rest /= 10;
        }
        return total;
    }
};

#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countEqualDigitSumPairs(vector<int>& nums) {
        unordered_map<int, int> seen;
        long long pairs = 0;
        for (int number : nums) {
            int digitSum = addDigits(number);
            int before = seen[digitSum];  // 0 when no earlier number has this digit sum
            pairs += before;
            seen[digitSum] = before + 1;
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

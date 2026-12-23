#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> combinationSum3(int k, int n) {
        vector<vector<int>> result;
        // Every set of k digits in increasing order, starting with 1, 2, ..., k.
        vector<int> digits;
        for (int digit = 1; digit <= k; digit++) digits.push_back(digit);
        while (true) {
            int total = 0;
            for (int digit : digits) total += digit;
            if (total == n) result.push_back(digits);
            // The next set: raise the last digit that can still go up, and restart the ones after it.
            int last = k - 1;
            while (last >= 0 && digits[last] == 10 - k + last) last--;
            if (last < 0) return result;
            digits[last]++;
            for (int i = last + 1; i < k; i++) digits[i] = digits[i - 1] + 1;
        }
    }
};

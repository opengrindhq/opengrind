#include <vector>
using namespace std;

class Solution {
public:
    int countDistinctIntegers(vector<int>& nums) {
        vector<int> full(nums);
        for (int x : nums) {
            int rest = x;
            int reversedX = 0;
            while (rest > 0) {
                int digit = rest % 10;
                int shifted = reversedX * 10; // make room for one more digit
                reversedX = shifted + digit;
                rest /= 10;
            }
            full.push_back(reversedX);
        }

        int count = 0;
        for (int i = 0; i < (int)full.size(); i++) {
            // Look for an equal value before position i. Only the first copy of a value is counted.
            int j = 0;
            while (j < i && full[j] != full[i]) j++;
            if (j == i) count++;
        }
        return count;
    }
};

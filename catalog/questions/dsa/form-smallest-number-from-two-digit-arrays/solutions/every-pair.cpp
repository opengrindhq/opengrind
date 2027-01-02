#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minNumber(vector<int>& nums1, vector<int>& nums2) {
        int best = 100;  // larger than any two-digit number
        for (int digit1 : nums1) {
            for (int digit2 : nums2) {
                int number;
                if (digit1 == digit2) {
                    number = digit1;
                } else {
                    number = min(digit1, digit2) * 10 + max(digit1, digit2);
                }
                best = min(best, number);
            }
        }
        return best;
    }
};

#include <vector>
using namespace std;

class Solution {
public:
    int averageValue(vector<int>& nums) {
        int total = 0;
        int count = 0;
        for (int n : nums) {
            // Even and divisible by 3 is the same as divisible by 6.
            if (n % 6 == 0) {
                total += n;
                count++;
            }
        }
        if (count == 0) {
            return 0;
        }
        return total / count;
    }
};

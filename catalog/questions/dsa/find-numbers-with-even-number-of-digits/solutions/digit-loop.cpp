#include <vector>
using namespace std;

class Solution {
public:
    int findNumbers(vector<int>& nums) {
        int total = 0;
        for (int value : nums) {
            int digits = 0;
            while (value > 0) {
                value /= 10;
                digits++;
            }
            if (digits % 2 == 0) {
                total++;
            }
        }
        return total;
    }
};

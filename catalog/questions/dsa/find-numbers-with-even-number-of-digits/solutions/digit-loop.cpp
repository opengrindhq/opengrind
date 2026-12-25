#include <vector>
using namespace std;

class Solution {
public:
    int findNumbers(vector<int>& nums) {
        int total = 0;
        for (int number : nums) {
            int rest = number;
            int digits = 0;
            while (rest > 0) {
                rest /= 10;
                digits++;
            }
            if (digits % 2 == 0) {
                total++;
            }
        }
        return total;
    }
};

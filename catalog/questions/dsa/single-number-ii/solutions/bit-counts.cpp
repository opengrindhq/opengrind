#include <vector>
using namespace std;

class Solution {
public:
    int singleNumber(vector<int>& nums) {
        unsigned int answer = 0;
        for (int bit = 0; bit < 32; bit++) {
            int ones = 0;
            for (int x : nums) {
                ones += ((unsigned int)x >> bit) & 1u;
            }
            if (ones % 3 != 0) {
                answer |= 1u << bit;
            }
        }
        return (int)answer;
    }
};

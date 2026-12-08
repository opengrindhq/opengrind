#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int ops = 0;
        int flipped = 0;
        for (int x : nums) {
            if (x == flipped) {
                ops++;
                flipped ^= 1;
            }
        }
        return ops;
    }
};

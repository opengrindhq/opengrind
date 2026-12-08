#include <vector>
using namespace std;

class Solution {
public:
    int maxSubarrays(vector<int>& nums) {
        int count = 0;
        int current = -1;
        for (int x : nums) {
            current &= x;
            if (current == 0) {
                count++;
                current = -1;
            }
        }
        return max(count, 1);
    }
};

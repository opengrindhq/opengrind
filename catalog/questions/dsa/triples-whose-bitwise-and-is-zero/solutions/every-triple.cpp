#include <vector>
using namespace std;

class Solution {
public:
    int countTriplets(vector<int>& nums) {
        int n = nums.size();
        int total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                int both = nums[i] & nums[j];
                for (int k = 0; k < n; k++) {
                    if ((both & nums[k]) == 0) total++;
                }
            }
        }
        return total;
    }
};

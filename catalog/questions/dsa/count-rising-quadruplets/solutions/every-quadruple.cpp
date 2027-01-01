#include <vector>
using namespace std;

class Solution {
public:
    long long countRisingQuadruplets(vector<int>& nums) {
        // Try every group of four positions and check the pattern.
        int n = nums.size();
        long long total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    for (int l = k + 1; l < n; l++) {
                        int first = nums[i], second = nums[j], third = nums[k], last = nums[l];
                        if (first < third && third < second && second < last) total++;
                    }
                }
            }
        }
        return total;
    }
};

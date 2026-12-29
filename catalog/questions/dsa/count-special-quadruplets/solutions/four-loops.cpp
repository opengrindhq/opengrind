#include <vector>
using namespace std;

class Solution {
public:
    int countQuadruplets(vector<int>& nums) {
        int n = nums.size();
        int total = 0;
        for (int a = 0; a < n; a++) {
            for (int b = a + 1; b < n; b++) {
                for (int c = b + 1; c < n; c++) {
                    for (int d = c + 1; d < n; d++) {
                        int firstThree = nums[a] + nums[b] + nums[c];
                        if (firstThree == nums[d]) total++;
                    }
                }
            }
        }
        return total;
    }
};

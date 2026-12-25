#include <vector>
using namespace std;

class Solution {
public:
    int tupleSameProduct(vector<int>& nums) {
        int n = nums.size();
        int count = 0;
        for (int a = 0; a < n; a++) {
            for (int b = 0; b < n; b++) {
                for (int c = 0; c < n; c++) {
                    for (int d = 0; d < n; d++) {
                        // The four positions must all be different.
                        bool different = a != b && a != c && a != d && b != c && b != d && c != d;
                        if (different && nums[a] * nums[b] == nums[c] * nums[d]) count++;
                    }
                }
            }
        }
        return count;
    }
};

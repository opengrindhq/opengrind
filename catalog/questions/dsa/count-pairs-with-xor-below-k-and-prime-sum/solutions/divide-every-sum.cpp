#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<int>& nums, int k) {
        int count = 0;
        int n = nums.size();
        for (int i = 0; i + 1 < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int xorValue = nums[i] ^ nums[j];
                int total = nums[i] + nums[j];
                int divisor = 0;
                if (xorValue < k) {
                    for (int d = 2; d * d <= total; d++) {
                        if (total % d == 0) {
                            divisor = d;
                            break;
                        }
                    }
                    if (total >= 2 && divisor == 0) {
                        count++;
                    }
                }
            }
        }
        return count;
    }
};

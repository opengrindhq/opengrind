#include <vector>
using namespace std;

class Solution {
public:
    int unequalTriplets(vector<int>& nums) {
        int n = nums.size();
        int count = 0;
        for (int i = 0; i < n - 2; i++) {
            int first = nums[i];
            for (int j = i + 1; j < n - 1; j++) {
                int second = nums[j];
                for (int k = j + 1; k < n; k++) {
                    int third = nums[k];
                    if (first != second && first != third && second != third) {
                        count++;
                    }
                }
            }
        }
        return count;
    }
};

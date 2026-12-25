#include <vector>
using namespace std;

class Solution {
public:
    int sumOfUnique(vector<int>& nums) {
        int total = 0;
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            int value = nums[i];
            bool repeated = false;
            for (int j = 0; j < n; j++) {
                if (j != i && nums[j] == value) {
                    repeated = true; // one other copy is enough
                    break;
                }
            }
            if (!repeated) {
                total += value;
            }
        }
        return total;
    }
};

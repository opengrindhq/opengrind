#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<int>& nums, int low, int high) {
        int n = nums.size();
        int count = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int value = nums[i] ^ nums[j];
                if (low <= value && value <= high) count++;
            }
        }
        return count;
    }
};

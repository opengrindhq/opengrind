#include <vector>
using namespace std;

class Solution {
public:
    long long countInversions(vector<int>& nums) {
        int n = nums.size();
        long long count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                if (nums[i] > nums[j]) count++;
            }
        }
        return count;
    }
};

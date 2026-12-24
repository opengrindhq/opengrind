#include <vector>
using namespace std;

class Solution {
public:
    long long countTriplets(vector<int>& nums, int target) {
        int n = nums.size();
        long long count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    int tripleSum = nums[i] + nums[j] + nums[k];
                    if (tripleSum < target) {
                        count++;
                    }
                }
            }
        }
        return count;
    }
};

#include <vector>
using namespace std;

class Solution {
public:
    vector<int> buildArray(vector<int>& nums) {
        int n = nums.size();
        // Each slot becomes its old value plus n times its answer.
        for (int i = 0; i < n; i++) {
            int named = nums[i];
            // The remainder by n is the old value, even in a slot that has already changed.
            int answer = nums[named] % n;
            int both = nums[i] + n * answer;
            nums[i] = both;
        }
        // Dividing by n drops the old value and leaves the answer.
        for (int i = 0; i < n; i++) {
            nums[i] /= n;
        }
        return nums;
    }
};

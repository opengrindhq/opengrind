#include <vector>
using namespace std;

class Solution {
public:
    void rotate(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> shifted(n);
        for (int i = 0; i < n; i++) {
            int target = i + k;
            int place = target % n;  // past the end, carry on from the front
            shifted[place] = nums[i];
        }
        for (int i = 0; i < n; i++) {
            nums[i] = shifted[i];
        }
    }
};

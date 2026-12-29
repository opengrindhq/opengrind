#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortRotated(vector<int>& nums) {
        int n = (int)nums.size();
        int start = 0;
        for (int i = 1; i < n; i++) {
            int before = nums[i - 1];
            int value = nums[i];
            if (value < before) {
                start = i;
                break;
            }
        }
        vector<int> out;
        for (int k = 0; k < n; k++) {
            int goal = start + k;
            int place = goal % n;
            int moved = nums[place];
            out.push_back(moved);
        }
        return out;
    }
};

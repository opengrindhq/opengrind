#include <vector>
using namespace std;

class Solution {
public:
    vector<int> floorAndCeil(vector<int>& nums, int x) {
        int n = nums.size();
        int lo = 0, hi = n;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (nums[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        int ceil = lo < n ? nums[lo] : -1;
        int floor;
        if (lo < n && nums[lo] == x) floor = x;
        else if (lo > 0) floor = nums[lo - 1];
        else floor = -1;
        return {floor, ceil};
    }
};

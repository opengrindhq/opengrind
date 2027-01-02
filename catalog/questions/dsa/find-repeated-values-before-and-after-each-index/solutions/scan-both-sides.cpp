#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> repeatFlags(vector<int>& nums) {
        int n = nums.size();
        string after(n, '0'), before(n, '0');
        for (int i = 0; i < n; i++) {
            int right = i + 1;
            while (right < n && nums[right] != nums[i]) right++;
            if (right < n) after[i] = '1';
            int left = i - 1;
            while (left >= 0 && nums[left] != nums[i]) left--;
            if (left >= 0) before[i] = '1';
        }
        return {after, before};
    }
};

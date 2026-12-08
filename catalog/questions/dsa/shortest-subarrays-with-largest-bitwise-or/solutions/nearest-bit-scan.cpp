#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestSubarrays(vector<int>& nums) {
        int n = nums.size();
        vector<int> answer(n, 1);
        int nearest[30];
        fill(nearest, nearest + 30, -1);
        for (int i = n - 1; i >= 0; i--) {
            for (int b = 0; b < 30; b++) {
                if ((nums[i] >> b) & 1) nearest[b] = i;
            }
            int far = i;
            for (int b = 0; b < 30; b++) far = max(far, nearest[b]);
            answer[i] = far - i + 1;
        }
        return answer;
    }
};

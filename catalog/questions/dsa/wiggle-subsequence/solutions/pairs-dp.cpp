#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int wiggleMaxLength(vector<int>& nums) {
        int n = nums.size();
        // The longest zigzag ending at nums[i], with a rise last and with a fall last. Alone, a value is 1.
        vector<int> up(n, 1);
        vector<int> down(n, 1);
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < i; j++) {
                if (nums[i] > nums[j]) {
                    up[i] = max(up[i], down[j] + 1);
                } else if (nums[i] < nums[j]) {
                    down[i] = max(down[i], up[j] + 1);
                }
            }
        }
        return max(*max_element(up.begin(), up.end()), *max_element(down.begin(), down.end()));
    }
};

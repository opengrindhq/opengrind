#include <vector>
using namespace std;

class Solution {
public:
    int minimumSum(vector<int>& nums) {
        int n = nums.size();
        int answer = -1;
        for (int a = 0; a < n - 2; a++) {
            for (int b = a + 1; b < n - 1; b++) {
                for (int c = b + 1; c < n; c++) {
                    if (nums[a] < nums[b] && nums[c] < nums[b]) {
                        int total = nums[a] + nums[b] + nums[c];
                        if (answer == -1 || total < answer) answer = total;
                    }
                }
            }
        }
        return answer;
    }
};

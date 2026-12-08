#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumSum(vector<int>& nums) {
        int n = nums.size();
        const int noValue = 1000000000;
        vector<int> before(n), after(n);
        int smallest = noValue;
        for (int j = 0; j < n; j++) {
            before[j] = smallest;
            smallest = min(smallest, nums[j]);
        }
        smallest = noValue;
        for (int j = n - 1; j >= 0; j--) {
            after[j] = smallest;
            smallest = min(smallest, nums[j]);
        }
        int answer = -1;
        for (int j = 0; j < n; j++) {
            if (before[j] < nums[j] && after[j] < nums[j]) {
                int total = before[j] + nums[j] + after[j];
                if (answer == -1 || total < answer) answer = total;
            }
        }
        return answer;
    }
};

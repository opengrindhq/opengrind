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
        for (int i = 0; i < n; i++) {
            before[i] = smallest;
            smallest = min(smallest, nums[i]);
        }
        smallest = noValue;
        for (int j = n - 1; j >= 0; j--) {
            after[j] = smallest;
            smallest = min(smallest, nums[j]);
        }
        int answer = -1;
        for (int middle = 0; middle < n; middle++) {
            if (before[middle] < nums[middle] && after[middle] < nums[middle]) {
                int total = before[middle] + nums[middle] + after[middle];
                if (answer == -1 || total < answer) answer = total;
            }
        }
        return answer;
    }
};

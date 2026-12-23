#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nextGreaterElements(vector<int>& nums) {
        int n = nums.size();
        vector<int> result;
        for (int i = 0; i < n; i++) {
            int answer = -1;
            for (int step = 1; step < n; step++) {
                int value = nums[(i + step) % n];
                if (value > nums[i]) {
                    answer = value;
                    break;
                }
            }
            result.push_back(answer);
        }
        return result;
    }
};

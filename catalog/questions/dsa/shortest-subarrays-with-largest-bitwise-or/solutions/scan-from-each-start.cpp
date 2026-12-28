#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestSubarrays(vector<int>& nums) {
        int n = nums.size();
        vector<int> answer(n, 1);
        for (int i = 0; i < n; i++) {
            int total = 0;  // the OR of everything from i to the end: the largest a run from i can reach
            for (int k = i; k < n; k++) total |= nums[k];
            int running = 0;
            for (int j = i; j < n; j++) {
                running |= nums[j];
                if (running == total) {
                    int length = j - i + 1;
                    answer[i] = length;
                    break;
                }
            }
        }
        return answer;
    }
};

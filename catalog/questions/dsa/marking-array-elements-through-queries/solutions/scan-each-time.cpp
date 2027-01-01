#include <vector>
using namespace std;

class Solution {
    int smallestUnmarked(const vector<int>& nums, const vector<bool>& marked) {
        int best = -1;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (!marked[i] && (best == -1 || nums[i] < nums[best])) best = i;
        }
        return best;
    }

public:
    vector<long long> unmarkedSumArray(vector<int>& nums, vector<vector<int>>& queries) {
        vector<bool> marked(nums.size(), false);
        long long total = 0;
        for (int x : nums) total += x;
        vector<long long> answer;
        for (auto& q : queries) {
            int index = q[0], k = q[1];
            if (!marked[index]) {
                marked[index] = true;
                total -= nums[index];
            }
            int taken = 0;
            while (taken < k) {
                int pick = smallestUnmarked(nums, marked);
                if (pick == -1) break;
                marked[pick] = true;
                total -= nums[pick];
                taken++;
            }
            answer.push_back(total);
        }
        return answer;
    }
};

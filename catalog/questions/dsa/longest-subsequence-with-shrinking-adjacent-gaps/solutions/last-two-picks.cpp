#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int longestShrinkingSubsequence(vector<int>& nums) {
        int n = nums.size();
        // length[i][j]: longest chain whose last two picks are positions i and j.
        vector<vector<int>> length(n, vector<int>(n, 0));
        int answer = min(n, 2);
        for (int j = 0; j < n; j++) {
            for (int i = 0; i < j; i++) {
                int gap = abs(nums[j] - nums[i]);
                int chain = 2;
                for (int k = 0; k < i; k++) {
                    if (abs(nums[i] - nums[k]) >= gap) chain = max(chain, length[k][i] + 1);
                }
                length[i][j] = chain;
                answer = max(answer, chain);
            }
        }
        return answer;
    }
};

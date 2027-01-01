#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> solveQueries(vector<int>& nums, vector<int>& queries) {
        int n = nums.size();
        vector<int> answers;
        for (int q : queries) {
            int best = -1;
            for (int j = 0; j < n; j++) {
                if (j == q || nums[j] != nums[q]) continue;
                int straight = abs(j - q);
                int around = n - straight;
                int gap = min(straight, around);
                if (best == -1 || gap < best) best = gap;
            }
            answers.push_back(best);
        }
        return answers;
    }
};

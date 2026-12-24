#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findUnsortedSubarray(vector<int>& nums) {
        int n = nums.size();
        vector<int> target = nums;
        sort(target.begin(), target.end());
        if (nums == target) return 0;
        int best = n;
        for (int i = 0; i < n; i++) {
            for (int j = i; j < n; j++) {
                if (j - i + 1 >= best) continue;
                vector<int> candidate = nums;
                sort(candidate.begin() + i, candidate.begin() + j + 1);
                if (candidate == target) best = j - i + 1;
            }
        }
        return best;
    }
};

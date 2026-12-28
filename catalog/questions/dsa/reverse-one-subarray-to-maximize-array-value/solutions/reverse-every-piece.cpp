#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxValueAfterReverse(vector<int>& nums) {
        int n = nums.size();
        long long best = 0;
        for (int left = 0; left < n; left++) {
            for (int right = left; right < n; right++) {
                vector<int> turned = nums;
                reverse(turned.begin() + left, turned.begin() + right + 1);
                long long score = 0;
                for (int i = 0; i + 1 < n; i++) score += abs(turned[i] - turned[i + 1]);
                best = max(best, score);
            }
        }
        return best;
    }
};

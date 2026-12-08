#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxScore(vector<int>& nums, int x) {
        const long long NEG = -(1LL << 60);
        long long best[2] = {NEG, NEG};  // best[p] is the highest score of a walk ending on parity p
        best[nums[0] % 2] = nums[0];
        long long answer = nums[0];
        for (size_t j = 1; j < nums.size(); j++) {
            int p = nums[j] % 2;
            // Come from the same parity for free, or from the other parity and pay x.
            long long here = nums[j] + max(best[p], best[1 - p] - x);
            best[p] = max(best[p], here);
            answer = max(answer, here);
        }
        return answer;
    }
};

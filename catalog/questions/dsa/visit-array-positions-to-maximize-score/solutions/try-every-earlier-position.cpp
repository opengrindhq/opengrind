#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxScore(vector<int>& nums, int x) {
        // best[j] is the highest score of a walk that ends at position j.
        vector<long long> best = {nums[0]};
        long long answer = nums[0];
        for (size_t j = 1; j < nums.size(); j++) {
            long long before = -(1LL << 60);
            for (size_t i = 0; i < j; i++) {
                // The score position i arrives with, after losing x if the parity changes.
                long long arrive = best[i] - (nums[i] % 2 != nums[j] % 2 ? x : 0);
                before = max(before, arrive);
            }
            long long here = before + nums[j];
            best.push_back(here);
            answer = max(answer, here);
        }
        return answer;
    }
};

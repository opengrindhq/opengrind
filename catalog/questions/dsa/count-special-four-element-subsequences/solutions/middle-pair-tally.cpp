#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long numberOfSubsequences(vector<int>& nums) {
        int n = nums.size();
        unordered_map<double, long long> leftTally;
        long long total = 0;
        for (int r = 0; r < n; r++) {
            // Quotients nums[s] / nums[r] for every s at least two places after r.
            unordered_map<double, long long> right;
            for (int s = r + 2; s < n; s++) {
                right[(double)nums[s] / nums[r]]++;
            }
            for (auto& entry : right) {
                auto found = leftTally.find(entry.first);
                if (found != leftTally.end()) {
                    total += found->second * entry.second;
                }
            }
            // The next r needs the left picks for q = r - 1 (p at most q - 2) in the tally.
            int q = r - 1;
            for (int p = 0; p < q - 1; p++) {
                leftTally[(double)nums[p] / nums[q]]++;
            }
        }
        return total;
    }
};

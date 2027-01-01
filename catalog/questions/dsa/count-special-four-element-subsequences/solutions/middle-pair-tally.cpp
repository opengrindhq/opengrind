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
            unordered_map<double, long long> rightTally;
            for (int s = r + 2; s < n; s++) {
                double quotient = (double)nums[s] / nums[r];
                rightTally[quotient]++;
            }
            long long found = 0;
            for (auto& entry : rightTally) {
                long long timesRight = entry.second;
                auto match = leftTally.find(entry.first);
                long long timesLeft = match == leftTally.end() ? 0 : match->second;
                found += timesLeft * timesRight;
            }
            total += found;
            // The next r needs the left picks for q = r - 1 (p at most q - 2) in the tally.
            int q = r - 1;
            for (int p = 0; p < q - 1; p++) {
                double joining = (double)nums[p] / nums[q];
                leftTally[joining]++;
            }
        }
        return total;
    }
};

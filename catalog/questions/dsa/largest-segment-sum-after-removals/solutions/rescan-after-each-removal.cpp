#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> maximumSegmentSum(vector<int>& nums, vector<int>& removeQueries) {
        int n = nums.size();
        vector<bool> removed(n, false);
        vector<long long> sums(n, 0);  // the running sum at each position
        vector<long long> answer;
        for (int index : removeQueries) {
            removed[index] = true;
            long long best = 0, run = 0;
            for (int k = 0; k < n; k++) {
                if (removed[k]) {
                    run = 0;  // a gap ends the segment
                } else {
                    run += nums[k];
                }
                sums[k] = run;
                best = max(best, run);
            }
            answer.push_back(best);
        }
        return answer;
    }
};

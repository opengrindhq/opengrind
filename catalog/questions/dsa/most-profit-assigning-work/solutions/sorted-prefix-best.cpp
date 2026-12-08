#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfitAssignment(vector<int>& difficulty, vector<int>& profit, vector<int>& worker) {
        int n = (int)difficulty.size();
        vector<pair<int, int>> jobs;
        for (int i = 0; i < n; i++) jobs.push_back({difficulty[i], profit[i]});
        sort(jobs.begin(), jobs.end());
        vector<int> levels, best;
        int top = 0;
        for (const auto& job : jobs) {
            top = max(top, job.second);
            levels.push_back(job.first);
            best.push_back(top);
        }
        long long total = 0;
        for (int ability : worker) {
            int i = (int)(upper_bound(levels.begin(), levels.end(), ability) - levels.begin());
            if (i > 0) total += best[i - 1];
        }
        return (int)total;
    }
};

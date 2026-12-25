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
        // best[i] is the highest profit among the jobs at positions 0 through i.
        vector<int> best;
        int top = 0;
        for (const auto& job : jobs) {
            top = max(top, job.second);
            best.push_back(top);
        }
        int total = 0;
        for (int ability : worker) {
            // Find the first position whose difficulty is above the ability.
            int lo = 0, hi = n;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                int level = jobs[mid].first;
                if (level <= ability) lo = mid + 1;
                else hi = mid;
            }
            // The hardest job this worker can do, or -1 when even the easiest is too hard.
            int last = lo - 1;
            int earned = last >= 0 ? best[last] : 0;
            total += earned;
        }
        return total;
    }
};

#include <algorithm>
#include <functional>
#include <numeric>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTimeRequired(vector<int>& jobs, int k) {
        this->jobs = jobs;
        sort(this->jobs.begin(), this->jobs.end(), greater<int>());
        this->k = k;
        long long total = accumulate(jobs.begin(), jobs.end(), 0LL);
        long long share = (total + k - 1) / k;  // an equal share of all the work, rounded up
        lower = max<long long>(this->jobs[0], share);  // no split can finish sooner than this
        loads.assign(k, 0);
        best = total;  // one worker doing every job
        place(0, 0);
        return (int)best;
    }

private:
    vector<int> jobs;
    vector<long long> loads;
    int k = 0;
    long long best = 0, lower = 0;

    void place(int i, long long busiest) {
        if (busiest >= best) return;
        if (i == (int)jobs.size()) {
            best = busiest;
            return;
        }
        set<long long> tried;
        for (int w = 0; w < k; w++) {
            long long load = loads[w];
            // Workers with the same total are interchangeable, so one try is enough.
            if (!tried.insert(load).second) continue;
            long long newLoad = load + jobs[i];
            if (newLoad >= best) continue;
            loads[w] = newLoad;
            place(i + 1, max(busiest, newLoad));
            loads[w] = load;
            if (best == lower) return;
        }
    }
};

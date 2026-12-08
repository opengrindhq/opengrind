#include <algorithm>
#include <functional>
#include <numeric>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTimeRequired(vector<int>& jobs, int k) {
        sort(jobs.begin(), jobs.end(), greater<int>());
        int n = jobs.size();
        long long total = accumulate(jobs.begin(), jobs.end(), 0LL);
        lower = max<long long>(jobs[0], (total + k - 1) / k);
        best = total;
        loads.assign(k, 0);
        this->jobs = jobs;
        this->k = k;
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
            // Workers with the same total are interchangeable, so one try is enough.
            if (tried.count(loads[w])) continue;
            tried.insert(loads[w]);
            long long newLoad = loads[w] + jobs[i];
            if (newLoad >= best) continue;
            loads[w] = newLoad;
            place(i + 1, max(busiest, newLoad));
            loads[w] -= jobs[i];
            if (best == lower) return;
        }
    }
};

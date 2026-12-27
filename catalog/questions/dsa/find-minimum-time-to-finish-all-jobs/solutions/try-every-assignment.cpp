#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTimeRequired(vector<int>& jobs, int k) {
        this->jobs = jobs;
        loads.assign(k, 0);
        best = accumulate(jobs.begin(), jobs.end(), 0LL);
        place(0);
        return (int)best;
    }

private:
    vector<int> jobs;
    vector<long long> loads;
    long long best = 0;

    void place(int i) {
        if (i == (int)jobs.size()) {
            best = min(best, *max_element(loads.begin(), loads.end()));
            return;
        }
        for (int w = 0; w < (int)loads.size(); w++) {
            loads[w] += jobs[i];
            place(i + 1);
            loads[w] -= jobs[i];
        }
    }
};

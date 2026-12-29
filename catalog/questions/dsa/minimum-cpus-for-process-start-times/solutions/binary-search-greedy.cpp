#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCpus(vector<long long>& starts, long long duration) {
        vector<long long> order = starts;
        sort(order.begin(), order.end());
        int n = order.size();
        long long target = order.back() + duration;

        int lo = 1, hi = n;  // with n CPUs nobody waits
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            vector<long long> finish = finishTimes(order, mid, duration);
            long long last = finish.back();  // the last in line is the last to finish
            if (last <= target) hi = mid;    // more CPUs work too; mid may still be the fewest
            else lo = mid + 1;               // fewer CPUs fail too
        }
        return lo;
    }

private:
    vector<long long> finishTimes(const vector<long long>& order, int cpus, long long duration) {
        int n = order.size();
        vector<long long> finish(n);
        for (int i = 0; i < n; i++) {
            long long ready = order[i];
            int before = i - cpus;  // the process whose CPU frees up first
            long long free = before >= 0 ? finish[before] : 0;
            long long begin = max(ready, free);
            finish[i] = begin + duration;
        }
        return finish;
    }
};

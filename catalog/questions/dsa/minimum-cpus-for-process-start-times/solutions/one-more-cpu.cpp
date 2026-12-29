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

        for (int cpus = 1; cpus <= n; cpus++) {
            vector<long long> finish;
            for (int i = 0; i < n; i++) {
                long long ready = order[i];
                int before = i - cpus;  // the process whose CPU frees up first
                long long free = before >= 0 ? finish[before] : 0;
                long long begin = max(ready, free);
                long long end = begin + duration;
                finish.push_back(end);
                if (end > target) break;  // nobody after this one ends any earlier
            }
            if (finish.back() <= target) return cpus;
        }
        return n;
    }
};

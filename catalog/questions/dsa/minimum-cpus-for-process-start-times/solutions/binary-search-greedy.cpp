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
        int lo = 1, hi = n;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (fits(order, mid, duration, target)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }

private:
    bool fits(const vector<long long>& order, int k, long long duration, long long target) {
        int n = order.size();
        vector<long long> finish(n);
        for (int i = 0; i < n; i++) {
            long long free = i >= k ? finish[i - k] : 0;
            finish[i] = max(order[i], free) + duration;
        }
        return finish[n - 1] <= target;
    }
};

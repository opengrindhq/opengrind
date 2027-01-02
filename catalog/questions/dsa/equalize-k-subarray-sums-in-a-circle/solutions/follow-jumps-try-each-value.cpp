#include <vector>
using namespace std;

class Solution {
public:
    long long makeSubKSumEqual(vector<int>& arr, int k) {
        int n = arr.size();
        vector<bool> placed(n, false);
        long long total = 0;
        for (int start = 0; start < n; start++) {
            if (placed[start]) {
                continue;
            }
            // Jump k places at a time from start. Every position reached must end up holding one value.
            vector<int> positions;
            int i = start;
            while (!placed[i]) {
                placed[i] = true;
                positions.push_back(i);
                i = (i + k) % n;
            }
            vector<long long> values;
            for (int p : positions) {
                values.push_back(arr[p]);
            }
            // Some value already in the group is a cheapest target, so price each one.
            long long best = -1;
            for (long long target : values) {
                long long cost = 0;
                for (long long v : values) {
                    long long gap = v > target ? v - target : target - v;
                    cost += gap;
                }
                if (best == -1 || cost < best) {
                    best = cost;
                }
            }
            total += best;
        }
        return total;
    }
};

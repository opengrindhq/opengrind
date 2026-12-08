#include <vector>
using namespace std;

class Solution {
public:
    vector<double> sampleStats(vector<int>& count) {
        long long total = 0, weighted = 0;
        int lo = -1, hi = -1, mode = 0;
        for (int v = 0; v < (int)count.size(); v++) {
            total += count[v];
            weighted += (long long)v * count[v];
            if (count[v] > 0) {
                if (lo < 0) lo = v;
                hi = v;
            }
            if (count[v] > count[mode]) mode = v;
        }
        double median;
        if (total % 2 == 1) {
            median = valueAt(count, total / 2);
        } else {
            median = (valueAt(count, total / 2 - 1) + valueAt(count, total / 2)) / 2.0;
        }
        return {(double)lo, (double)hi, (double)weighted / total, median, (double)mode};
    }

private:
    int valueAt(const vector<int>& count, long long position) {
        long long seen = 0;
        for (int v = 0; v < (int)count.size(); v++) {
            seen += count[v];
            if (seen > position) return v;
        }
        return -1;
    }
};

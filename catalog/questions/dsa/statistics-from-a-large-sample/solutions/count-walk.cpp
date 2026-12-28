#include <vector>
using namespace std;

class Solution {
public:
    vector<double> sampleStats(vector<int>& count) {
        long long total = 0, weighted = 0;
        int minimum = -1, maximum = -1, mode = 0;
        for (int v = 0; v < (int)count.size(); v++) {
            int copies = count[v];
            if (copies == 0) continue;  // v is not in the sample
            if (minimum < 0) minimum = v;
            maximum = v;
            long long part = (long long)v * copies;
            total += copies;
            weighted += part;
            if (copies > count[mode]) mode = v;
        }
        double median;
        if (total % 2 == 1) {
            median = valueAt(count, total / 2);
        } else {
            int low = valueAt(count, total / 2 - 1);
            int high = valueAt(count, total / 2);
            median = (low + high) / 2.0;
        }
        return {(double)minimum, (double)maximum, (double)weighted / total, median, (double)mode};
    }

private:
    // The value at this 0-based place in the sorted sample: walk the counts until they pass it.
    int valueAt(const vector<int>& count, long long place) {
        long long seen = 0;
        for (int v = 0; v < (int)count.size(); v++) {
            int copies = count[v];
            seen += copies;
            if (seen > place) return v;
        }
        return -1;
    }
};

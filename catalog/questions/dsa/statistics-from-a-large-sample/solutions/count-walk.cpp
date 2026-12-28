#include <vector>
using namespace std;

class Solution {
public:
    vector<double> sampleStats(vector<int>& count) {
        vector<int> present;  // the values in the sample, smallest first
        for (int v = 0; v < (int)count.size(); v++) {
            if (count[v] > 0) present.push_back(v);
        }
        int minimum = present.front(), maximum = present.back();
        long long total = 0, weighted = 0;
        int mode = minimum;
        for (int v : present) {
            int copies = count[v];
            long long part = (long long)v * copies;
            total += copies;
            weighted += part;
            if (copies > count[mode]) mode = v;
        }
        double median;
        if (total % 2 == 1) {
            median = valueAt(count, present, total / 2);
        } else {
            int low = valueAt(count, present, total / 2 - 1);
            int high = valueAt(count, present, total / 2);
            median = (low + high) / 2.0;
        }
        return {(double)minimum, (double)maximum, (double)weighted / total, median, (double)mode};
    }

private:
    // The value at this 0-based place in the sorted sample: walk the counts until they pass it.
    int valueAt(const vector<int>& count, const vector<int>& present, long long place) {
        long long seen = 0;
        for (int v : present) {
            int copies = count[v];
            seen += copies;
            if (seen > place) return v;
        }
        return -1;
    }
};

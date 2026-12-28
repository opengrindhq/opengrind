#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<double> sampleStats(vector<int>& count) {
        vector<int> present;  // the values in the sample
        for (int v = 0; v < (int)count.size(); v++) {
            if (count[v] > 0) present.push_back(v);
        }
        vector<int> xs;
        for (int v : present) {
            int copies = count[v];
            xs.insert(xs.end(), copies, v);
        }
        sort(xs.begin(), xs.end());
        size_t n = xs.size();
        double median;
        if (n % 2 == 1) {
            median = xs[n / 2];
        } else {
            int low = xs[n / 2 - 1], high = xs[n / 2];
            median = (low + high) / 2.0;
        }
        long long sum = 0;
        for (int x : xs) sum += x;
        double mean = (double)sum / n;
        int mode = present[0];
        for (int v : present) {
            if (count[v] > count[mode]) mode = v;
        }
        return {(double)xs.front(), (double)xs.back(), mean, median, (double)mode};
    }
};

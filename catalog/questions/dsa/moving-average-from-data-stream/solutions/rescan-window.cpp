#include <algorithm>
#include <vector>
using namespace std;

class MovingAverage {
    int size;
    vector<int> values;  // every value ever added

public:
    MovingAverage(int size) : size(size) {}

    double next(int val) {
        values.push_back(val);
        int start = max(0, (int)values.size() - size);
        vector<int> window(values.begin() + start, values.end());
        long long total = 0;
        for (int v : window) {
            total += v;
        }
        int held = window.size();
        return (double)total / held;
    }
};

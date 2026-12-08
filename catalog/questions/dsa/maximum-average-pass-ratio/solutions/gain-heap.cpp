#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    double maxAverageRatio(vector<vector<int>>& classes, int extraStudents) {
        auto gain = [](double p, double t) { return (p + 1) / (t + 1) - p / t; };
        // Max-heap of (gain, passes, total).
        priority_queue<tuple<double, int, int>> heap;
        for (auto& c : classes) {
            heap.push(make_tuple(gain(c[0], c[1]), c[0], c[1]));
        }
        for (int k = 0; k < extraStudents; k++) {
            tuple<double, int, int> top = heap.top();
            heap.pop();
            int p = get<1>(top) + 1, t = get<2>(top) + 1;
            heap.push(make_tuple(gain(p, t), p, t));
        }
        double total = 0;
        while (!heap.empty()) {
            tuple<double, int, int> entry = heap.top();
            heap.pop();
            total += (double)get<1>(entry) / get<2>(entry);
        }
        return total / classes.size();
    }
};

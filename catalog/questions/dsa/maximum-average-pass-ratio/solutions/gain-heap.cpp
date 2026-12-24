#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    double maxAverageRatio(vector<vector<int>>& classes, int extraStudents) {
        // How much a class's ratio rises if one more student joins and passes.
        auto gain = [](double p, double t) { return (p + 1) / (t + 1) - p / t; };
        int n = classes.size();
        vector<int> passes(n), totals(n);
        vector<double> gains(n);
        priority_queue<pair<double, int>> heap;  // a max-heap of (gain, class)
        for (int i = 0; i < n; i++) {
            passes[i] = classes[i][0];
            totals[i] = classes[i][1];
            gains[i] = gain(passes[i], totals[i]);
            heap.push({gains[i], i});
        }
        for (int k = 0; k < extraStudents; k++) {
            int i = heap.top().second;  // the class with the largest gain
            heap.pop();
            passes[i]++;
            totals[i]++;
            gains[i] = gain(passes[i], totals[i]);  // the only gain that changed
            heap.push({gains[i], i});
        }
        double average = 0;
        for (int i = 0; i < n; i++) average += (double)passes[i] / totals[i] / n;
        return average;
    }
};

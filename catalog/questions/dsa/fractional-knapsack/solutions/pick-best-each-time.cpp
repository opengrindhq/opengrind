#include <algorithm>
#include <cmath>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    double fractionalKnapsack(vector<int>& values, vector<int>& weights, int capacity) {
        int n = values.size();
        vector<double> rates(n);
        for (int i = 0; i < n; i++) rates[i] = (double)values[i] / weights[i];
        vector<int> unused(n);
        iota(unused.begin(), unused.end(), 0);
        double total = 0;
        int filled = 0;
        while (!unused.empty() && filled < capacity) {
            auto at = max_element(unused.begin(), unused.end(), [&](int a, int b) { return rates[a] < rates[b]; });
            int best = *at;
            unused.erase(at);
            int room = capacity - filled;
            int take = min(weights[best], room);
            double gain = (double)values[best] * take / weights[best];
            total += gain;
            filled += take;
        }
        return round(total * 1e6) / 1e6;
    }
};

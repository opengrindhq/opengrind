#include <algorithm>
#include <cmath>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    double fractionalKnapsack(vector<int>& values, vector<int>& weights, int capacity) {
        int n = values.size();
        // Highest value per unit of weight first: each unit of room goes to the best item still left.
        vector<double> rates(n);
        for (int i = 0; i < n; i++) rates[i] = (double)values[i] / weights[i];
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return rates[a] > rates[b]; });
        double total = 0;
        int filled = 0;
        for (int i : order) {
            int room = capacity - filled;
            if (room == 0) break;
            int take = min(weights[i], room);
            double gain = (double)values[i] * take / weights[i];
            total += gain;
            filled += take;
        }
        return round(total * 1e6) / 1e6;
    }
};

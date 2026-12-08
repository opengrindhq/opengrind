#include <algorithm>
#include <cmath>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    double fractionalKnapsack(vector<int>& values, vector<int>& weights, int capacity) {
        vector<int> order(values.size());
        iota(order.begin(), order.end(), 0);
        // Highest value per unit of weight first: each unit of room goes to the best item still left.
        sort(order.begin(), order.end(), [&](int a, int b) {
            return (double)values[a] / weights[a] > (double)values[b] / weights[b];
        });
        double total = 0;
        long long left = capacity;
        for (int i : order) {
            if (left == 0) break;
            long long take = min((long long)weights[i], left);
            total += (double)values[i] * take / weights[i];
            left -= take;
        }
        return round(total * 1e6) / 1e6;
    }
};

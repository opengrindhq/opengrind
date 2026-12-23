#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double mincostToHireWorkers(vector<int>& quality, vector<int>& wage, int k) {
        int n = quality.size();
        vector<double> rates(n);  // the least each worker takes per unit of quality
        for (int i = 0; i < n; i++) rates[i] = (double)wage[i] / quality[i];
        double best = 1e18;
        for (int i = 0; i < n; i++) {
            double rate = rates[i];  // worker i sets the rate for the whole group
            vector<int> allowed;
            for (int j = 0; j < n; j++) {
                if (rates[j] <= rate) allowed.push_back(quality[j]);
            }
            if ((int)allowed.size() < k) continue;
            sort(allowed.begin(), allowed.end());
            // The k smallest qualities are the cheapest at this rate.
            long long total = 0;
            for (int j = 0; j < k; j++) total += allowed[j];
            double cost = rate * total;
            best = min(best, cost);
        }
        return best;
    }
};

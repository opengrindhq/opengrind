#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    long long minTour(vector<vector<int>>& dist) {
        int n = dist.size();
        long long best = -1;
        vector<int> order(n - 1);
        iota(order.begin(), order.end(), 1);
        do {
            long long out = 0;
            int here = 0;
            for (int city : order) {
                out += dist[here][city];
                here = city;
            }
            long long home = dist[here][0];
            long long total = out + home;
            if (best < 0 || total < best) best = total;
        } while (next_permutation(order.begin(), order.end()));
        return best;
    }
};

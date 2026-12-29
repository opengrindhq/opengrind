#include <cstdlib>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    long long minTotalCost(vector<int>& xs, vector<int>& ys, vector<int>& num_people) {
        set<int> x_places(xs.begin(), xs.end());
        set<int> y_places(ys.begin(), ys.end());
        long long best = -1;
        for (int y : y_places) {
            for (int x : x_places) {
                // What standing at (x, y) costs: the part paid along x, then the part paid along y.
                long long x_part = 0;
                long long y_part = 0;
                for (size_t i = 0; i < xs.size(); i++) {
                    x_part += (long long)num_people[i] * abs(xs[i] - x);
                    y_part += (long long)num_people[i] * abs(ys[i] - y);
                }
                long long total = x_part + y_part;
                if (best < 0 || total < best) best = total;
            }
        }
        return best;
    }
};

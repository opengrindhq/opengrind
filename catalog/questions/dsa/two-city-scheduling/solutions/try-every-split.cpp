#include <climits>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int twoCitySchedCost(vector<vector<int>>& costs) {
        int people = costs.size();
        int n = people / 2;
        int best = INT_MAX;
        // Every way to choose the n candidates who fly to city A, starting with the first n.
        vector<int> to_a(n);
        iota(to_a.begin(), to_a.end(), 0);
        while (true) {
            vector<bool> chosen(people, false);
            for (int i : to_a) chosen[i] = true;
            int fares_a = 0, fares_b = 0;
            for (int i = 0; i < people; ++i) {
                if (chosen[i]) fares_a += costs[i][0];
                else fares_b += costs[i][1];
            }
            int total = fares_a + fares_b;
            if (total < best) best = total;
            // The next choice: raise the last position that still can go up, and restart the ones after it.
            int k = n - 1;
            while (k >= 0 && to_a[k] == people - n + k) --k;
            if (k < 0) return best;
            ++to_a[k];
            for (int j = k + 1; j < n; ++j) to_a[j] = to_a[j - 1] + 1;
        }
    }
};

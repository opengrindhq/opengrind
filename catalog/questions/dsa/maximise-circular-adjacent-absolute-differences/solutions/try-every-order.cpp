#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCircularSum(vector<int>& arr) {
        int n = arr.size();
        if (n == 0) return 0;
        vector<int> order = arr;
        sort(order.begin(), order.end());
        vector<int> gaps(n);
        int best = 0;
        // A circle has no start, so the first value can stay where it is.
        do {
            int total = 0;
            for (int i = 0; i < n; i++) {
                gaps[i] = abs(order[i] - order[(i + 1) % n]);
                total += gaps[i];
            }
            best = max(best, total);
        } while (next_permutation(order.begin() + 1, order.end()));
        return best;
    }
};

#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countBuses(vector<int>& stops) {
        int n = stops.size();
        vector<int> counts = stops;
        for (int i = 1; i <= n; i++) {
            int here = counts[i - 1];
            for (int m = 2 * i; m <= n; m += i) counts[m - 1] -= here;
        }
        return counts;
    }
};

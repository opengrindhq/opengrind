#include <vector>
using namespace std;

class Solution {
public:
    bool carPooling(vector<vector<int>>& trips, int capacity) {
        // The road is at most 1000 kilometres, so checking each one is fast enough at the limits.
        for (int km = 0; km <= 1000; km++) {
            int load = 0;
            for (const auto& trip : trips) {
                int passengers = trip[0], start = trip[1], end = trip[2];
                if (start <= km && km < end) {
                    load += passengers;
                }
            }
            if (load > capacity) {
                return false;
            }
        }
        return true;
    }
};

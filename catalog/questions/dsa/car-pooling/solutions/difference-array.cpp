#include <vector>
using namespace std;

class Solution {
public:
    bool carPooling(vector<vector<int>>& trips, int capacity) {
        // change[km] is how many people board at km minus how many get off at km.
        vector<int> change(1002, 0);
        for (const auto& trip : trips) {
            int passengers = trip[0], start = trip[1], end = trip[2];
            change[start] += passengers;
            change[end] -= passengers;
        }
        int load = 0;
        for (int km = 0; km <= 1000; km++) {
            load += change[km];
            if (load > capacity) {
                return false;
            }
        }
        return true;
    }
};

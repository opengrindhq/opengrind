#include <vector>
using namespace std;

class Solution {
public:
    int minTrips(vector<int>& weights, int k) {
        int trips = 1;
        long long load = 0;
        for (int w : weights) {
            if (load + w > k) {
                trips++;
                load = w;
            } else {
                load += w;
            }
        }
        return trips;
    }
};

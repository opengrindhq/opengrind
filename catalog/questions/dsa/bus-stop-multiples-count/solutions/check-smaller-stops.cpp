#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countBuses(vector<int>& stops) {
        int n = stops.size();
        vector<int> starts;
        for (int stop = 1; stop <= n; stop++) {
            int here = stops[stop - 1];
            int taken = 0;  // buses here that started at a smaller stop
            for (int earlier = 1; earlier < stop; earlier++) {
                if (stop % earlier == 0) taken += starts[earlier - 1];
            }
            starts.push_back(here - taken);
        }
        return starts;
    }
};

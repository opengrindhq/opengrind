#include <vector>
using namespace std;

class Solution {
public:
    int firstDayBeenInAllRooms(vector<int>& nextVisit) {
        const long long mod = 1000000007LL;
        int n = nextVisit.size();
        vector<long long> firstDay(n, 0);  // the day each room is first visited
        for (int i = 0; i + 1 < n; i++) {
            int back = nextVisit[i];
            // The trip from back to i took this many days the first time, and takes the same again.
            // Add mod first: after earlier remainders, the difference can be negative.
            long long repeat = (firstDay[i] - firstDay[back] + mod) % mod;
            // One day to go back, the repeated trip, and one day to step on.
            long long arrive = (firstDay[i] + 1 + repeat + 1) % mod;
            firstDay[i + 1] = arrive;
        }
        return (int)firstDay[n - 1];
    }
};

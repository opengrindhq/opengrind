#include <vector>
using namespace std;

class Solution {
public:
    int firstDayBeenInAllRooms(vector<int>& nextVisit) {
        const long long mod = 1000000007LL;
        int n = nextVisit.size();
        vector<long long> visits(n, 0);
        int room = 0;
        long long day = 0;
        while (true) {
            visits[room] += 1;
            long long count = visits[room];  // today's visit included
            if (room == n - 1) {
                return (int)(day % mod);
            }
            if (count % 2 == 1) {
                room = nextVisit[room];
            } else {
                room = room + 1;
            }
            day += 1;
        }
    }
};

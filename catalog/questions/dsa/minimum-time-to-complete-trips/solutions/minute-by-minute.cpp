#include <vector>
using namespace std;

class Solution {
public:
    long long minimumTime(vector<int>& time, int totalTrips) {
        // Try every minute in turn, counting the trips finished by then.
        long long minute = 0;
        while (true) {
            minute++;
            long long trips = 0;
            for (int tripTime : time) trips += minute / tripTime;
            if (trips >= totalTrips) return minute;
        }
    }
};

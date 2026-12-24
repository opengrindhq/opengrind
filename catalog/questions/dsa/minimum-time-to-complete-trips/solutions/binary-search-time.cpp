#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumTime(vector<int>& time, int totalTrips) {
        // The fastest bus alone reaches the target by this time, so the answer is no larger.
        long long low = 1;
        long long high = (long long)(*min_element(time.begin(), time.end())) * totalTrips;
        while (low < high) {
            long long mid = low + (high - low) / 2;
            // A bus finishes one trip for each whole trip time that fits into mid.
            long long trips = 0;
            for (int tripTime : time) trips += mid / tripTime;
            if (trips >= totalTrips) {
                high = mid;  // mid is enough, so every later time is too; mid may still be the least
            } else {
                low = mid + 1;  // mid is too early, so every earlier time is too
            }
        }
        return low;
    }
};

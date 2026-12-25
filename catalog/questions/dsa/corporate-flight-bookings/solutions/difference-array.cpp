#include <vector>
using namespace std;

class Solution {
public:
    vector<int> corpFlightBookings(vector<vector<int>>& bookings, int n) {
        // Index f is flight f, and index 0 stays unused. Slot n + 1 is for bookings that end at flight n.
        vector<int> diff(n + 2, 0);
        for (auto& booking : bookings) {
            int first = booking[0], last = booking[1], seats = booking[2];
            diff[first] += seats;
            int after = last + 1;  // the first flight the booking doesn't cover
            diff[after] -= seats;
        }
        vector<int> answer;
        answer.reserve(n);
        int total = 0;
        for (int flight = 1; flight <= n; flight++) {
            total += diff[flight];
            answer.push_back(total);
        }
        return answer;
    }
};

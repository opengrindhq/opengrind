#include <vector>
using namespace std;

class Solution {
public:
    vector<int> corpFlightBookings(vector<vector<int>>& bookings, int n) {
        // Index f is flight f. The spare slot n + 1 takes back the seats of bookings that end at flight n.
        vector<int> diff(n + 2, 0);
        for (auto& booking : bookings) {
            diff[booking[0]] += booking[2];
            diff[booking[1] + 1] -= booking[2];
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

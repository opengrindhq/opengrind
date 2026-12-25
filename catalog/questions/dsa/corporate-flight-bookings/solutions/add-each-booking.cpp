#include <vector>
using namespace std;

class Solution {
public:
    vector<int> corpFlightBookings(vector<vector<int>>& bookings, int n) {
        vector<int> answer(n, 0);
        for (auto& booking : bookings) {
            int first = booking[0], last = booking[1], seats = booking[2];
            for (int flight = first; flight <= last; flight++) {
                answer[flight - 1] += seats;
            }
        }
        return answer;
    }
};

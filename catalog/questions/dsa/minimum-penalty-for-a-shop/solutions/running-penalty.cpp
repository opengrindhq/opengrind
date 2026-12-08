#include <string>
using namespace std;

class Solution {
public:
    int bestClosingTime(string customers) {
        // Closing at hour 0 costs one for each customer. Closing one hour later changes the penalty by
        // +1 for a quiet hour and -1 for an hour with a customer.
        int penalty = 0;
        for (char c : customers) {
            if (c == 'Y') penalty++;
        }
        int best = penalty, bestHour = 0;
        for (int hour = 1; hour <= (int)customers.size(); hour++) {
            penalty += customers[hour - 1] == 'N' ? 1 : -1;
            if (penalty < best) {
                best = penalty;
                bestHour = hour;
            }
        }
        return bestHour;
    }
};

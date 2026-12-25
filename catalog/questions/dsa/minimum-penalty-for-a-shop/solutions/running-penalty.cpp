#include <string>
using namespace std;

class Solution {
public:
    int bestClosingTime(string customers) {
        int turnedAway = 0;  // closing at hour 0 turns every customer away
        for (char c : customers) {
            if (c == 'Y') turnedAway++;
        }
        int penalty = turnedAway;
        int best = penalty, bestHour = 0;
        for (int hour = 1; hour <= (int)customers.size(); hour++) {
            // Closing at `hour` instead of one hour earlier opens one more hour, and c says who came in it:
            // nobody costs 1 more, a customer costs 1 less.
            char c = customers[hour - 1];
            penalty += c == 'N' ? 1 : -1;
            if (penalty < best) {  // strictly lower, so a tie keeps the earlier hour
                best = penalty;
                bestHour = hour;
            }
        }
        return bestHour;
    }
};

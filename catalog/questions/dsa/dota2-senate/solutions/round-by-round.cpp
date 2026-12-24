#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string predictPartyVictory(string senate) {
        string seats = senate;
        while (seats.find('R') != string::npos && seats.find('D') != string::npos) {
            int m = seats.size();
            vector<bool> banned(m, false);
            for (int i = 0; i < m; i++) {
                if (banned[i]) continue;
                // Ban the nearest opponent after this senator who still has a vote, wrapping round to the start.
                for (int step = 1; step < m; step++) {
                    int j = (i + step) % m;
                    if (!banned[j] && seats[j] != seats[i]) {
                        banned[j] = true;
                        break;
                    }
                }
            }
            string left;
            for (int i = 0; i < m; i++) {
                if (!banned[i]) left += seats[i];
            }
            seats = left;
        }
        return seats.find('R') != string::npos ? "Radiant" : "Dire";
    }
};

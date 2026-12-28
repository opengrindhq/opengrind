#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool sumGame(string num) {
        int half = num.size() / 2;
        string board = num;
        vector<int> spots;
        double first = 0, second = 0;
        for (int i = 0; i < (int)num.size(); i++) {
            if (num[i] == '?') spots.push_back(i);
            // 4.5 is the middle of 0 to 9. Halves are exact in a double.
            double worth = num[i] == '?' ? 4.5 : num[i] - '0';
            if (i < half) {
                first += worth;
            } else {
                second += worth;
            }
        }
        if (spots.size() % 2 == 1) return true;

        vector<double> leads = {first - second};
        for (int turn = 0; turn < (int)spots.size(); turn++) {
            int spot = spots[turn];
            string player = turn % 2 == 0 ? "Alice" : "Bob";
            double lead = leads.back();
            double shift;
            if (player == "Alice") {
                shift = lead >= 0 ? 4.5 : -4.5;
            } else {
                shift = max(-4.5, min(4.5, -lead));
            }
            int digit = spot < half ? 4.5 + shift : 4.5 - shift;
            board[spot] = '0' + digit;
            double after = lead + shift;
            leads.push_back(after);
        }
        return leads.back() != 0;
    }
};

#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
    bool flips(int button, int bulb) {
        if (button == 1) return true;
        if (button == 2) return bulb % 2 == 0;
        if (button == 3) return bulb % 2 == 1;
        return bulb % 3 == 1;
    }

    string press(string pattern, const vector<bool>& row) {
        for (size_t bulb = 0; bulb < pattern.size(); bulb++) {
            if (row[bulb]) pattern[bulb] = pattern[bulb] == '1' ? '0' : '1';
        }
        return pattern;
    }

public:
    int flipLights(int n, int presses) {
        vector<vector<bool>> wiring;  // one row for each button: does it flip each bulb?
        for (int button = 1; button <= 4; button++) {
            vector<bool> row;
            for (int bulb = 1; bulb <= n; bulb++) row.push_back(flips(button, bulb));
            wiring.push_back(row);
        }

        set<string> reached = {string(n, '1')};  // 1 is on, 0 is off
        for (int count = 1; count <= presses; count++) {
            set<string> before = reached;
            reached.clear();
            for (const string& pattern : before) {
                // A set keeps each pattern once, however many ways lead to it.
                for (const auto& row : wiring) reached.insert(press(pattern, row));
            }
        }
        return (int)reached.size();
    }
};

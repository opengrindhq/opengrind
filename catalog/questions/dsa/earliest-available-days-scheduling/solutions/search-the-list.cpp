#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string scheduleMatches(vector<int>& occupied, int m) {
        int last = *max_element(occupied.begin(), occupied.end());
        string out;
        int booked = 0;
        for (int day = 1; day <= last; day++) {
            bool blocked = false;
            for (size_t i = 0; i < occupied.size(); i++) {
                if (occupied[i] == day) {
                    blocked = true;
                    break;
                }
            }
            if (day > 1) out += ' ';
            if (!blocked && booked < m) {
                out += 'X';
                booked++;
            } else {
                out += to_string(day);
            }
        }
        if (booked < m) return "No schedule";
        return out;
    }
};

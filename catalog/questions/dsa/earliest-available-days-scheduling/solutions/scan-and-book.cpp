#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string scheduleMatches(vector<int>& occupied, int m) {
        int last = *max_element(occupied.begin(), occupied.end());
        vector<bool> blocked(last + 1, false);
        int free = last;
        for (int listed : occupied) {
            if (!blocked[listed]) {
                blocked[listed] = true;
                free--;
            }
        }
        if (m > free) return "No schedule";
        string out;
        int booked = 0;
        for (int day = 1; day <= last; day++) {
            if (day > 1) out += ' ';
            if (!blocked[day] && booked < m) {
                out += 'X';
                booked++;
            } else {
                out += to_string(day);
            }
        }
        return out;
    }
};

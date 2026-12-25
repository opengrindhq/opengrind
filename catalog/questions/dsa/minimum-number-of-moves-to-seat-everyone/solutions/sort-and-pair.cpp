#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minMovesToSeat(vector<int>& seats, vector<int>& students) {
        vector<int> seatLine = seats;
        vector<int> studentLine = students;
        sort(seatLine.begin(), seatLine.end());
        sort(studentLine.begin(), studentLine.end());
        int total = 0;
        for (size_t i = 0; i < seatLine.size(); i++) {
            int student = studentLine[i], seat = seatLine[i];
            int walk = abs(student - seat);
            total += walk;
        }
        return total;
    }
};

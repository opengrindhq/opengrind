#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int numberOfRounds(string loginTime, string logoutTime) {
        int start = stoi(loginTime.substr(0, 2)) * 60 + stoi(loginTime.substr(3, 2));
        int end = stoi(logoutTime.substr(0, 2)) * 60 + stoi(logoutTime.substr(3, 2));
        if (end < start) end += 24 * 60;
        int firstStart = (start + 14) / 15 * 15;  // the first round that starts at or after the login
        int lastEnd = end / 15 * 15;  // the last round that ends at or before the logout
        int rounds = (lastEnd - firstStart) / 15;
        return max(0, rounds);  // below 0 when login and logout fall inside one round
    }
};

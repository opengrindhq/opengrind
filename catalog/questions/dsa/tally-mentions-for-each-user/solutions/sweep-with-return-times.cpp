#include <algorithm>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countMentions(int numberOfUsers, vector<vector<string>>& events) {
        vector<int> mentions(numberOfUsers, 0);
        // A user is online at any time from their return time on; 0 means they never went offline.
        vector<int> backOnlineAt(numberOfUsers, 0);
        vector<vector<string>> ordered = events;
        // A status change at a time is applied before any message at that time.
        stable_sort(ordered.begin(), ordered.end(), [](const vector<string>& a, const vector<string>& b) {
            int timeA = stoi(a[1]), timeB = stoi(b[1]);
            if (timeA != timeB) return timeA < timeB;
            return (a[0] == "OFFLINE") > (b[0] == "OFFLINE");
        });
        for (const auto& event : ordered) {
            int now = stoi(event[1]);
            const string& payload = event[2];
            if (event[0] == "OFFLINE") {
                int user = stoi(payload);
                backOnlineAt[user] = now + 60;
            } else if (payload == "ALL") {
                for (int user = 0; user < numberOfUsers; user++) mentions[user]++;
            } else if (payload == "HERE") {
                for (int user = 0; user < numberOfUsers; user++) {
                    if (backOnlineAt[user] <= now) mentions[user]++;
                }
            } else {
                istringstream tokens(payload);
                string token;
                while (tokens >> token) mentions[stoi(token.substr(2))]++;
            }
        }
        return mentions;
    }
};

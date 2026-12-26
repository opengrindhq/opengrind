#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string mostBookedRoom(vector<string>& events) {
        unordered_map<string, int> counts;
        for (const string& event : events) {
            if (event[0] == '+') {
                string room = event.substr(1);
                counts[room]++;
            }
        }
        string best;
        int bestCount = 0;
        for (const auto& entry : counts) {
            const string& room = entry.first;
            int count = entry.second;
            if (count > bestCount || (count == bestCount && room < best)) {
                best = room;
                bestCount = count;
            }
        }
        return best;
    }
};

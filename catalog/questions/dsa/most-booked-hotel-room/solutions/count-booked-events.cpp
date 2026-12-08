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
                counts[event.substr(1)]++;
            }
        }
        string best;
        int bestCount = 0;
        for (const auto& entry : counts) {
            if (entry.second > bestCount || (entry.second == bestCount && entry.first < best)) {
                best = entry.first;
                bestCount = entry.second;
            }
        }
        return best;
    }
};

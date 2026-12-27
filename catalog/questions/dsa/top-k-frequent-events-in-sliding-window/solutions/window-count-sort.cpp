#include <algorithm>
#include <map>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> topEvents(vector<int>& times, vector<string>& names) {
        map<string, int> counts;
        int left = 0;
        for (int right = 0; right < (int)times.size(); right++) {
            const string& name = names[right];
            counts[name]++;
            // Drop events that are not after the cutoff, so only the last minute is counted.
            int cutoff = times[right] - 60;
            while (times[left] <= cutoff) {
                const string& old = names[left];
                counts[old]--;
                if (counts[old] == 0) counts.erase(old);
                left++;
            }
        }
        // Highest count first; a tie goes to the name that comes first.
        vector<pair<string, int>> ranked(counts.begin(), counts.end());
        sort(ranked.begin(), ranked.end(), [](const pair<string, int>& a, const pair<string, int>& b) {
            if (a.second != b.second) return a.second > b.second;
            return a.first < b.first;
        });
        vector<string> result;
        for (size_t i = 0; i < ranked.size() && i < 3; i++) result.push_back(ranked[i].first);
        return result;
    }
};

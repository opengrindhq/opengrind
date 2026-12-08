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
            counts[names[right]]++;
            while (times[left] <= times[right] - 60) {
                if (--counts[names[left]] == 0) counts.erase(names[left]);
                left++;
            }
        }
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

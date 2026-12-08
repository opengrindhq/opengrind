#include <algorithm>
#include <map>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> topKServices(vector<int>& timestamps, vector<string>& services, vector<int>& latencies, int k) {
        int latest = *max_element(timestamps.begin(), timestamps.end());
        map<string, vector<int>> groups;
        for (size_t i = 0; i < timestamps.size(); i++) {
            if (timestamps[i] > latest - 3600) groups[services[i]].push_back(latencies[i]);
        }
        vector<pair<int, string>> ranked;
        for (auto &entry : groups) {
            vector<int> &values = entry.second;
            sort(values.begin(), values.end());
            int rank = (99 * (int)values.size() + 99) / 100;
            ranked.push_back({-values[rank - 1], entry.first});
        }
        sort(ranked.begin(), ranked.end());
        vector<string> out;
        for (size_t i = 0; i < ranked.size() && (int)i < k; i++) out.push_back(ranked[i].second);
        return out;
    }
};

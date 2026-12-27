#include <algorithm>
#include <map>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> topKServices(vector<int>& timestamps, vector<string>& services, vector<int>& latencies, int k) {
        int latest = *max_element(timestamps.begin(), timestamps.end());
        int cutoff = latest - 3600;
        map<string, vector<int>> groups;
        for (size_t i = 0; i < timestamps.size(); i++) {
            if (timestamps[i] > cutoff) groups[services[i]].push_back(latencies[i]);
        }
        unordered_map<string, int> p99;
        for (auto &entry : groups) {
            vector<int> &values = entry.second;
            sort(values.begin(), values.end());
            int rank = (99 * (int)values.size() + 99) / 100;
            p99[entry.first] = values[rank - 1];
        }
        vector<string> names;
        for (auto &entry : p99) names.push_back(entry.first);
        sort(names.begin(), names.end(), [&](const string &a, const string &b) {
            int pa = p99[a], pb = p99[b];
            return pa != pb ? pa > pb : a < b;
        });
        vector<string> top(names.begin(), names.begin() + min(k, (int)names.size()));
        return top;
    }
};

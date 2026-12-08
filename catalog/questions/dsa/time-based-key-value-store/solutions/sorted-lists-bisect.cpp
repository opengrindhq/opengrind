#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class TimeMap {
    // For each key, the timestamps and the values in the order they were set. Timestamps only increase.
    unordered_map<string, vector<int>> times;
    unordered_map<string, vector<string>> values;

public:
    TimeMap() {}

    void set(string key, string value, int timestamp) {
        times[key].push_back(timestamp);
        values[key].push_back(value);
    }

    string get(string key, int timestamp) {
        auto it = times.find(key);
        if (it == times.end()) return "";
        const vector<int>& stamps = it->second;
        // How many timestamps are at or before the query; the last of them holds the answer.
        size_t i = upper_bound(stamps.begin(), stamps.end(), timestamp) - stamps.begin();
        return i == 0 ? "" : values[key][i - 1];
    }
};

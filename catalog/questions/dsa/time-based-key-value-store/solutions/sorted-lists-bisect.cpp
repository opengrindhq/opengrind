#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class TimeMap {
    unordered_map<string, vector<int>> times;      // key -> timestamps, in the order they were set (always increasing)
    unordered_map<string, vector<string>> values;  // key -> values, in the same order

public:
    TimeMap() {}

    void set(string key, string value, int timestamp) {
        times[key].push_back(timestamp);
        values[key].push_back(value);
    }

    string get(string key, int timestamp) {
        auto found = times.find(key);
        if (found == times.end()) return "";
        const vector<int>& stamps = found->second;
        // Every time before lo is at or before the query. Every time from hi on is after it.
        int lo = 0, hi = stamps.size();
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int stamp = stamps[mid];
            if (stamp <= timestamp) lo = mid + 1;
            else hi = mid;
        }
        return lo > 0 ? values[key][lo - 1] : "";
    }
};

#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class TimeMap {
    unordered_map<string, vector<pair<int, string>>> history;  // key -> its (timestamp, value) entries, oldest first

public:
    TimeMap() {}

    void set(string key, string value, int timestamp) {
        history[key].push_back({timestamp, value});
    }

    string get(string key, int timestamp) {
        auto found = history.find(key);
        if (found == history.end()) return "";
        const vector<pair<int, string>>& entries = found->second;
        // Walk back from the newest entry until one is not too late.
        for (int i = (int)entries.size() - 1; i >= 0; i--) {
            int stamp = entries[i].first;
            if (stamp <= timestamp) return entries[i].second;
        }
        return "";
    }
};

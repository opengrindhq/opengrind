#include <algorithm>
#include <sstream>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class LogSystem {
    const vector<string> LEVELS = {"Year", "Month", "Day", "Hour", "Minute", "Second"};
    vector<pair<int, string>> logs;

    static vector<int> fields(const string& ts, int keep) {
        vector<int> parts;
        stringstream stream(ts);
        string part;
        while ((int)parts.size() < keep && getline(stream, part, ':')) parts.push_back(stoi(part));
        return parts;
    }

public:
    LogSystem() {}

    void put(int id, string timestamp) {
        logs.push_back({id, timestamp});
    }

    vector<int> retrieve(string start, string end, string granularity) {
        int keep = find(LEVELS.begin(), LEVELS.end(), granularity) - LEVELS.begin() + 1;
        vector<int> lo = fields(start, keep), hi = fields(end, keep);
        vector<int> result;
        for (auto& log : logs) {
            vector<int> key = fields(log.second, keep);
            // Two vectors compare field by field, from the first one down.
            if (lo <= key && key <= hi) result.push_back(log.first);
        }
        sort(result.begin(), result.end());
        return result;
    }
};

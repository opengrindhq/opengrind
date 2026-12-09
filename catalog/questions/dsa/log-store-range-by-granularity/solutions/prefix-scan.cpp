#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class LogSystem {
    vector<pair<int, string>> logs;

    static int cut(const string& granularity) {
        // How many characters of "YYYY:MM:DD:HH:MM:SS" each granularity keeps.
        if (granularity == "Year") return 4;
        if (granularity == "Month") return 7;
        if (granularity == "Day") return 10;
        if (granularity == "Hour") return 13;
        if (granularity == "Minute") return 16;
        return 19;
    }

public:
    LogSystem() {}

    void put(int id, string timestamp) {
        logs.push_back({id, timestamp});
    }

    vector<int> retrieve(string start, string end, string granularity) {
        int n = cut(granularity);
        string lo = start.substr(0, n), hi = end.substr(0, n);
        vector<int> result;
        for (auto& log : logs) {
            string key = log.second.substr(0, n);
            if (lo <= key && key <= hi) result.push_back(log.first);
        }
        sort(result.begin(), result.end());
        return result;
    }
};

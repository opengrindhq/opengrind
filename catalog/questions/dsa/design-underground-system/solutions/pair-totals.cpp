#include <string>
#include <unordered_map>
#include <utility>
using namespace std;

class UndergroundSystem {
    unordered_map<int, pair<string, int>> tappedIn;  // rider id -> (station, time of tap-in)
    unordered_map<string, pair<long long, int>> totals;  // "start,end" -> (sum of trip durations, number of trips)

public:
    UndergroundSystem() {}

    void checkIn(int id, string stationName, int t) {
        tappedIn[id] = {stationName, t};
    }

    void checkOut(int id, string stationName, int t) {
        auto [start, tIn] = tappedIn[id];
        tappedIn.erase(id);
        int duration = t - tIn;
        string pair = start + "," + stationName;  // no name holds a comma, so two pairs never share a key
        auto& entry = totals[pair];
        entry.first += duration;
        entry.second++;
    }

    double getAverageTime(string startStation, string endStation) {
        string pair = startStation + "," + endStation;
        auto [total, count] = totals[pair];
        return (double)total / count;
    }
};

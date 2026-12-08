#include <map>
#include <string>
#include <unordered_map>
#include <utility>
using namespace std;

class UndergroundSystem {
    // rider id -> the station and the time of the tap-in
    unordered_map<int, pair<string, int>> trips;
    // (start, end) -> {sum of trip durations, number of trips}
    map<pair<string, string>, pair<long long, int>> totals;

public:
    UndergroundSystem() {}

    void checkIn(int id, string stationName, int t) {
        trips[id] = {stationName, t};
    }

    void checkOut(int id, string stationName, int t) {
        auto [start, tIn] = trips[id];
        trips.erase(id);
        auto& entry = totals[{start, stationName}];
        entry.first += t - tIn;
        entry.second++;
    }

    double getAverageTime(string startStation, string endStation) {
        auto& entry = totals[{startStation, endStation}];
        return (double)entry.first / entry.second;
    }
};

#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class UndergroundSystem {
    struct Trip {
        string start, end;
        int duration;
    };

    unordered_map<int, pair<string, int>> tappedIn;  // rider id -> (station, time of tap-in)
    vector<Trip> trips;  // every finished trip

public:
    UndergroundSystem() {}

    void checkIn(int id, string stationName, int t) {
        tappedIn[id] = {stationName, t};
    }

    void checkOut(int id, string stationName, int t) {
        auto [start, tIn] = tappedIn[id];
        tappedIn.erase(id);
        int duration = t - tIn;
        trips.push_back({start, stationName, duration});
    }

    double getAverageTime(string startStation, string endStation) {
        // Read every finished trip, and add up the times of those that went this way.
        long long total = 0;  // the sum can pass the int range
        int count = 0;
        for (const Trip& trip : trips) {
            if (trip.start == startStation && trip.end == endStation) {
                total += trip.duration;
                count++;
            }
        }
        return (double)total / count;
    }
};

#include <algorithm>
#include <cmath>
#include <map>
#include <string>
using namespace std;

class RoutingRegistry {
    struct Region {
        double lat, lon;
        int capacity;
        bool healthy;
    };
    static constexpr double EARTH_RADIUS_KM = 6371.0;
    map<string, Region> regions;

    static double haversineKm(double lat1, double lon1, double lat2, double lon2) {
        const double pi = acos(-1.0);
        double p1 = lat1 * pi / 180, p2 = lat2 * pi / 180;
        double dp = p2 - p1;
        double dl = (lon2 - lon1) * pi / 180;
        double northSouth = sin(dp / 2) * sin(dp / 2);
        double across = sin(dl / 2) * sin(dl / 2);
        // East-west gaps shrink toward the poles.
        double shrink = cos(p1) * cos(p2);
        double eastWest = shrink * across;
        // Rounding can push the sum just past 1 for opposite points.
        double a = min(1.0, northSouth + eastWest);
        return 2 * EARTH_RADIUS_KM * asin(sqrt(a));
    }

public:
    bool addRegion(string name, double lat, double lon, int capacity) {
        if (regions.count(name)) return false;
        regions[name] = Region{lat, lon, capacity, true};
        return true;
    }

    bool setHealth(string name, bool healthy) {
        auto it = regions.find(name);
        if (it == regions.end()) return false;
        it->second.healthy = healthy;
        return true;
    }

    string nearest(double lat, double lon) {
        bool found = false;
        string bestName;
        double bestDistance = 0;
        // The map is sorted by name, so an exact tie keeps the earlier name.
        for (const auto& kv : regions) {
            const Region& r = kv.second;
            if (!r.healthy || r.capacity <= 0) continue;
            double distance = haversineKm(lat, lon, r.lat, r.lon);
            if (!found || distance < bestDistance) {
                found = true;
                bestName = kv.first;
                bestDistance = distance;
            }
        }
        return found ? bestName : "none";
    }
};

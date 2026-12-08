#include <algorithm>
#include <deque>
#include <map>
#include <set>
#include <tuple>
#include <vector>
using namespace std;

class Router {
    int limit;
    deque<tuple<int, int, int>> fifo;   // stored packets, oldest first
    set<tuple<int, int, int>> stored;   // the same packets, for duplicate checks
    map<int, vector<int>> times;        // per destination: timestamps in arrival order, so sorted
    map<int, int> head;                 // per destination: how many of those timestamps have left

    tuple<int, int, int> removeOldest() {
        tuple<int, int, int> key = fifo.front();
        fifo.pop_front();
        stored.erase(key);
        head[get<1>(key)]++;
        return key;
    }

public:
    Router(int memoryLimit) : limit(memoryLimit) {}

    bool addPacket(int source, int destination, int timestamp) {
        tuple<int, int, int> key(source, destination, timestamp);
        if (stored.count(key)) return false;
        if ((int)fifo.size() == limit) removeOldest();
        fifo.push_back(key);
        stored.insert(key);
        times[destination].push_back(timestamp);
        return true;
    }

    vector<int> forwardPacket() {
        if (fifo.empty()) return {};
        tuple<int, int, int> key = removeOldest();
        return {get<0>(key), get<1>(key), get<2>(key)};
    }

    int getCount(int destination, int startTime, int endTime) {
        auto it = times.find(destination);
        if (it == times.end()) return 0;
        const vector<int>& t = it->second;
        int h = head[destination];
        auto lo = lower_bound(t.begin() + h, t.end(), startTime);
        auto hi = upper_bound(t.begin() + h, t.end(), endTime);
        return (int)(hi - lo);
    }
};

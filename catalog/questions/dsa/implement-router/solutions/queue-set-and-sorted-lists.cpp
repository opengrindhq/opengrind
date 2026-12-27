#include <algorithm>
#include <deque>
#include <map>
#include <set>
#include <tuple>
#include <vector>
using namespace std;

class Router {
    int memoryLimit;
    deque<tuple<int, int, int>> queue;  // stored packets, oldest first
    set<tuple<int, int, int>> stored;   // the same packets, for duplicate checks
    map<int, vector<int>> times;        // per destination: timestamps in arrival order, so sorted
    map<int, int> head;                 // per destination: how many of those timestamps have left

    tuple<int, int, int> removeOldest() {
        tuple<int, int, int> key = queue.front();
        queue.pop_front();
        stored.erase(key);
        head[get<1>(key)]++;
        return key;
    }

public:
    Router(int memoryLimit) : memoryLimit(memoryLimit) {}

    bool addPacket(int source, int destination, int timestamp) {
        tuple<int, int, int> key(source, destination, timestamp);
        if (stored.count(key)) return false;
        if ((int)queue.size() == memoryLimit) removeOldest();
        queue.push_back(key);
        stored.insert(key);
        times[destination].push_back(timestamp);
        return true;
    }

    vector<int> forwardPacket() {
        if (queue.empty()) return {};
        tuple<int, int, int> key = removeOldest();
        return {get<0>(key), get<1>(key), get<2>(key)};
    }

    int getCount(int destination, int startTime, int endTime) {
        auto it = times.find(destination);
        if (it == times.end()) return 0;
        const vector<int>& own = it->second;
        int gone = head[destination];
        auto first = lower_bound(own.begin() + gone, own.end(), startTime);  // first time still stored that is in the range
        auto after = upper_bound(own.begin() + gone, own.end(), endTime);    // first time past the range
        return (int)(after - first);
    }
};

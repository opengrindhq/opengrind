#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class EventEmitter {
    // For each event, its listeners in the order added: (id, is once).
    unordered_map<string, vector<pair<int, bool>>> listeners;

public:
    EventEmitter() {}

    void subscribe(string event, int listenerId) {
        listeners[event].push_back({listenerId, false});
    }

    void once(string event, int listenerId) {
        listeners[event].push_back({listenerId, true});
    }

    bool off(string event, int listenerId) {
        auto it = listeners.find(event);
        if (it == listeners.end()) return false;
        auto& list = it->second;
        for (size_t i = 0; i < list.size(); i++) {
            if (list[i].first == listenerId) {
                list.erase(list.begin() + i);
                return true;
            }
        }
        return false;
    }

    vector<int> emit(string event) {
        vector<int> ran;
        auto it = listeners.find(event);
        if (it == listeners.end()) return ran;
        auto& list = it->second;
        vector<pair<int, bool>> kept;
        for (auto& entry : list) {
            ran.push_back(entry.first);
            if (!entry.second) kept.push_back(entry);
        }
        list.swap(kept);
        return ran;
    }

    int listenerCount(string event) {
        auto it = listeners.find(event);
        return it == listeners.end() ? 0 : (int)it->second.size();
    }
};

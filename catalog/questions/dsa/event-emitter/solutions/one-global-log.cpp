#include <string>
#include <vector>
using namespace std;

class EventEmitter {
    struct Entry {
        string event;
        int id;
        bool isOnce;
    };

    // Every listener of every event, in the order added.
    vector<Entry> log;

public:
    EventEmitter() {}

    void subscribe(string event, int listenerId) {
        log.push_back({event, listenerId, false});
    }

    void once(string event, int listenerId) {
        log.push_back({event, listenerId, true});
    }

    bool off(string event, int listenerId) {
        for (size_t i = 0; i < log.size(); i++) {
            if (log[i].event == event && log[i].id == listenerId) {
                log.erase(log.begin() + i);
                return true;
            }
        }
        return false;
    }

    vector<int> emit(string event) {
        vector<int> ran;
        for (auto& entry : log) {
            if (entry.event == event) ran.push_back(entry.id);
        }
        if (!ran.empty()) {
            vector<Entry> kept;
            for (auto& entry : log) {
                if (!(entry.event == event && entry.isOnce)) kept.push_back(entry);
            }
            log.swap(kept);
        }
        return ran;
    }

    int listenerCount(string event) {
        int count = 0;
        for (auto& entry : log) {
            if (entry.event == event) count++;
        }
        return count;
    }
};

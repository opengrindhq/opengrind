#include <climits>
#include <string>
#include <unordered_map>
using namespace std;

class AllOne {
    unordered_map<string, int> counts;  // key -> its count

public:
    void inc(string key) {
        counts[key]++;
    }

    void dec(string key) {
        counts[key]--;
        if (counts[key] == 0) counts.erase(key);
    }

    string getMaxKey() {
        string best = "";
        int highest = 0;
        for (auto& [stored, count] : counts) {
            if (count > highest) {
                best = stored;
                highest = count;
            }
        }
        return best;
    }

    string getMinKey() {
        string best = "";
        int lowest = INT_MAX;
        for (auto& [stored, count] : counts) {
            if (count < lowest) {
                best = stored;
                lowest = count;
            }
        }
        return best;
    }
};

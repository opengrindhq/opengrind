#include <string>
#include <unordered_map>
using namespace std;

class MapSum {
    unordered_map<string, int> items;

public:
    MapSum() {}

    void insert(string key, int val) {
        items[key] = val;
    }

    int sum(string prefix) {
        int total = 0;
        for (const auto& [key, val] : items) {
            if (key.compare(0, prefix.size(), prefix) == 0) {
                total += val;
            }
        }
        return total;
    }
};

#include <unordered_map>
using namespace std;

class FrequencyTracker {
    unordered_map<int, int> count;  // number -> how many copies it has

public:
    FrequencyTracker() {}

    void add(int number) {
        count[number]++;
    }

    void deleteOne(int number) {
        auto it = count.find(number);
        if (it != count.end() && it->second > 0) it->second--;
    }

    bool hasFrequency(int frequency) {
        for (const auto& [number, copies] : count) {
            if (copies == frequency) return true;
        }
        return false;
    }
};

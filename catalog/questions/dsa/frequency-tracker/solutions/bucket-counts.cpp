#include <unordered_map>
using namespace std;

class FrequencyTracker {
    unordered_map<int, int> count;        // number -> how many copies it has
    unordered_map<int, int> numbersWith;  // copies -> how many numbers have exactly that many

public:
    FrequencyTracker() {}

    void add(int number) {
        int old = count[number];
        if (old > 0) numbersWith[old]--;
        count[number] = old + 1;
        numbersWith[old + 1]++;
    }

    void deleteOne(int number) {
        auto it = count.find(number);
        if (it == count.end()) return;
        int old = it->second;
        numbersWith[old]--;
        if (old > 1) {
            it->second = old - 1;
            numbersWith[old - 1]++;
        } else {
            count.erase(it);
        }
    }

    bool hasFrequency(int frequency) {
        auto it = numbersWith.find(frequency);
        return it != numbersWith.end() && it->second > 0;
    }
};

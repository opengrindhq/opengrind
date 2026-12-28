#include <unordered_map>
using namespace std;

class FrequencyTracker {
    unordered_map<int, int> count;        // number -> how many copies it has
    unordered_map<int, int> numbersWith;  // copies -> how many numbers have exactly that many

public:
    FrequencyTracker() {}

    void add(int number) {
        int old = count[number];
        int now = old + 1;
        if (old > 0) numbersWith[old]--;
        count[number] = now;
        numbersWith[now]++;
    }

    void deleteOne(int number) {
        auto it = count.find(number);
        if (it == count.end()) return;
        int old = it->second;
        int now = old - 1;
        numbersWith[old]--;
        if (now > 0) {
            it->second = now;
            numbersWith[now]++;
        } else {
            count.erase(it);
        }
    }

    bool hasFrequency(int frequency) {
        auto it = numbersWith.find(frequency);
        return it != numbersWith.end() && it->second > 0;
    }
};

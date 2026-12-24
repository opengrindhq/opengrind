#include <unordered_map>
using namespace std;

class TwoSum {
    unordered_map<long long, int> counts;

public:
    TwoSum() {}

    void add(int number) {
        counts[number]++;
    }

    bool find(int value) {
        for (auto &[x, copies] : counts) {
            long long partner = (long long)value - x;  // wide, so value minus x cannot overflow
            if (partner == x) {
                if (copies >= 2) return true;
            } else if (counts.count(partner)) {
                return true;
            }
        }
        return false;
    }
};

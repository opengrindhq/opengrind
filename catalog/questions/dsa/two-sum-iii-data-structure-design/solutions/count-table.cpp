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
        for (auto &[x, c] : counts) {
            long long y = (long long)value - x;  // wide, so value minus x cannot overflow
            if (y == x) {
                if (c >= 2) return true;
            } else if (counts.count(y)) {
                return true;
            }
        }
        return false;
    }
};

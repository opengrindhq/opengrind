#include <algorithm>
using namespace std;

class Solution {
    int distance;
    // One charge between every two walks is always enough: then no walk drops the battery.
    int enough;

    // The fewest charges any plan from here ends with.
    int plan(int miles, int run, int battery, int charges) {
        if (miles == distance) return charges;
        int best = distance;
        if (run <= battery) {  // walk
            best = min(best, plan(miles + 1, run + 1, battery - run, charges));
        }
        if (charges < enough) {  // charge
            best = min(best, plan(miles, 0, battery + 1, charges + 1));
        }
        return best;
    }

public:
    int minHours(int distance, int battery) {
        this->distance = distance;
        enough = distance - 1;
        return distance + plan(0, 0, battery, 0);
    }
};

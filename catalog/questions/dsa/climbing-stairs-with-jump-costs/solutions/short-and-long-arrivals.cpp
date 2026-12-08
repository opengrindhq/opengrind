#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minClimbCost(int stairs, int costOne, int costTwo, int costThree) {
        const long long INF = 1LL << 60;
        vector<long long> shortArrival(stairs + 1, INF), longArrival(stairs + 1, INF);
        shortArrival[0] = 0;
        for (int i = 1; i <= stairs; i++) {
            shortArrival[i] = min(shortArrival[i - 1], longArrival[i - 1]) + costOne;
            if (i >= 2) longArrival[i] = min(longArrival[i], shortArrival[i - 2] + costTwo);
            if (i >= 3) longArrival[i] = min(longArrival[i], shortArrival[i - 3] + costThree);
        }
        return (int)min(shortArrival[stairs], longArrival[stairs]);
    }
};

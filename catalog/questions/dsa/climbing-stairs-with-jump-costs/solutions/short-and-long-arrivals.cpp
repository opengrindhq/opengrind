#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minClimbCost(int stairs, int costOne, int costTwo, int costThree) {
        const long long INF = 1LL << 60;
        vector<long long> shortArrival(stairs + 1, INF), longArrival(stairs + 1, INF);
        shortArrival[0] = 0;  // the ground: any jump may start here
        for (int i = 1; i <= stairs; i++) {
            // A 1-step jump may follow any jump.
            long long before = min(shortArrival[i - 1], longArrival[i - 1]);
            long long byOne = before + costOne;
            shortArrival[i] = byOne;
            // A long jump may not follow a long jump, so it reads shortArrival only.
            long long byTwo = i >= 2 ? shortArrival[i - 2] + costTwo : INF;
            long long byThree = i >= 3 ? shortArrival[i - 3] + costThree : INF;
            long long byLong = min(byTwo, byThree);
            longArrival[i] = byLong;
        }
        long long answer = min(shortArrival[stairs], longArrival[stairs]);
        return (int)answer;
    }
};

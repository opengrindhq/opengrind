#include <array>
#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    long long minNumberOfSeconds(int mountainHeight, vector<int>& workerTimes) {
        // Each entry is {second this worker would finish one more metre, worker, metres it has so far}.
        priority_queue<array<long long, 3>, vector<array<long long, 3>>, greater<>> heap;
        for (int worker = 0; worker < (int)workerTimes.size(); worker++) {
            heap.push({workerTimes[worker], worker, 0});
        }
        long long seconds = 0;
        for (int metre = 1; metre <= mountainHeight; metre++) {
            auto [finish, worker, done] = heap.top();  // the soonest finisher takes this metre
            heap.pop();
            seconds = finish;  // offers only grow, so the latest one taken is the largest
            done++;
            long long extra = workerTimes[worker] * (done + 1);  // each metre is slower than the one before
            long long nextFinish = finish + extra;
            heap.push({nextFinish, worker, done});
        }
        return seconds;
    }
};

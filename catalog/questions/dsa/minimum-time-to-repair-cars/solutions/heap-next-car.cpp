#include <algorithm>
#include <array>
#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    long long repairCars(vector<int>& ranks, int cars) {
        // Each entry is {minute this mechanic would finish one more car, rank, cars it has so far}.
        vector<array<long long, 3>> first;
        for (int rank : ranks) first.push_back({rank, rank, 0});
        priority_queue<array<long long, 3>, vector<array<long long, 3>>, greater<>> heap(greater<>(), move(first));
        long long minutes = 0;
        for (int car = 1; car <= cars; car++) {
            auto [finish, rank, done] = heap.top();  // the soonest finisher takes this car
            heap.pop();
            minutes = max(minutes, finish);
            done++;
            long long nextFinish = rank * (done + 1) * (done + 1);
            heap.push({nextFinish, rank, done});
        }
        return minutes;
    }
};

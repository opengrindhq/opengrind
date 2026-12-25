#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
    vector<int> room;

    // The least total distance for robot k and every robot after it, with the room left now.
    long long assign(size_t k, const vector<int>& robot, const vector<vector<int>>& factory) {
        if (k == robot.size()) return 0;
        long long x = robot[k];
        long long best = LLONG_MAX;
        for (size_t j = 0; j < factory.size(); j++) {
            if (room[j] > 0) {
                long long pos = factory[j][0];
                room[j]--;
                long long walk = x < pos ? pos - x : x - pos;
                long long rest = assign(k + 1, robot, factory);
                long long cost = walk + rest;
                room[j]++;
                best = min(best, cost);
            }
        }
        return best;
    }

public:
    long long minimumTotalDistance(vector<int>& robot, vector<vector<int>>& factory) {
        room.clear();
        for (const vector<int>& site : factory) room.push_back(site[1]);
        return assign(0, robot, factory);
    }
};

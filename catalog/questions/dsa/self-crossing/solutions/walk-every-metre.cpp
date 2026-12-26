#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool isSelfCrossing(vector<int>& distance) {
        int dirs[4][2] = {{0, 1}, {-1, 0}, {0, -1}, {1, 0}};
        long long x = 0, y = 0;
        unordered_set<long long> seen;
        seen.insert(key(x, y));
        for (int i = 0; i < (int)distance.size(); i++) {
            int dx = dirs[i % 4][0], dy = dirs[i % 4][1];
            for (int step = 0; step < distance[i]; step++) {
                x += dx;
                y += dy;
                if (seen.count(key(x, y))) return true;
                seen.insert(key(x, y));
            }
        }
        return false;
    }

private:
    // One number for each point: y stays far below 2^31 on any walk short enough to finish.
    long long key(long long x, long long y) {
        return x * 4294967296LL + y;
    }
};

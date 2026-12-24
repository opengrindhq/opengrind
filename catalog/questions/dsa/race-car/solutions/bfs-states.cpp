#include <array>
#include <cstdlib>
#include <queue>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int racecar(int target) {
        // Some shortest program stays within this limit, so the search can too, and it ends.
        int limit = 2 * target + 1;
        long long width = 2LL * limit + 1;
        auto key = [&](int p, int s) { return (p + limit) * width + (s + limit); };
        // (position, speed), packed into one number -> instructions in the shortest program that gets there
        unordered_map<long long, int> fewest;
        fewest[key(0, 1)] = 0;
        std::queue<array<int, 3>> queue;
        queue.push({0, 1, 0});
        while (!queue.empty()) {
            auto [pos, speed, steps] = queue.front();
            queue.pop();
            if (pos == target) return steps;
            array<array<int, 2>, 2> moves = {{
                {pos + speed, speed * 2},       // A
                {pos, speed > 0 ? -1 : 1},      // R
            }};
            int after = steps + 1;
            for (auto [p, s] : moves) {
                if (abs(p) <= limit && abs(s) <= limit && !fewest.count(key(p, s))) {
                    fewest[key(p, s)] = after;
                    queue.push({p, s, after});
                }
            }
        }
        return -1;
    }
};

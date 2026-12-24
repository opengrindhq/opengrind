using namespace std;

class Solution {
public:
    int brokenCalc(int startValue, int target) {
        // No shortest route climbs past twice the larger number, so the search stops there.
        long long limit = 2LL * max(startValue, target);
        unordered_map<long long, int> dist;
        dist[startValue] = 0;
        std::queue<long long> queue;
        queue.push(startValue);
        while (!queue.empty()) {
            long long value = queue.front();
            queue.pop();
            int presses = dist[value];
            if (value == target) {
                return presses;
            }
            long long doubled = value * 2;
            long long lowered = value - 1;
            for (long long nxt : {doubled, lowered}) {
                if (nxt >= 0 && nxt <= limit && !dist.count(nxt)) {
                    dist[nxt] = presses + 1;
                    queue.push(nxt);
                }
            }
        }
        return -1;
    }
};

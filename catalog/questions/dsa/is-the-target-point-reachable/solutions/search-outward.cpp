class Solution {
public:
    bool isReachable(int targetX, int targetY) {
        pair<long long, long long> target = {targetX, targetY};
        long long limit = 2LL * max(targetX, targetY);
        set<pair<long long, long long>> reached = {{1, 1}};
        vector<pair<long long, long long>> wave = {{1, 1}};
        while (!wave.empty() && !reached.count(target)) {
            vector<pair<long long, long long>> nextWave;
            for (auto [x, y] : wave) {
                vector<pair<long long, long long>> points = {{x, y - x}, {x - y, y}, {2 * x, y}, {x, 2 * y}};
                for (auto point : points) {
                    bool inside = min(point.first, point.second) >= 1 && max(point.first, point.second) <= limit;
                    if (inside && reached.insert(point).second) {
                        nextWave.push_back(point);
                    }
                }
            }
            wave = nextWave;
        }
        return reached.count(target) > 0;
    }
};

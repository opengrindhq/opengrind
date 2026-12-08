class Solution {
public:
    int fillKnapsack(int m, int capacity, vector<int>& weights, vector<int>& colors) {
        vector<vector<int>> groups(m);
        for (size_t i = 0; i < weights.size(); i++) {
            groups[colors[i] - 1].push_back(weights[i]);
        }
        vector<bool> reachable(capacity + 1, false);
        reachable[0] = true;
        for (const auto& group : groups) {
            if (group.empty()) return -1;
            vector<bool> following(capacity + 1, false);
            for (int t = 0; t <= capacity; t++) {
                if (!reachable[t]) continue;
                for (int w : group) {
                    if (t + w <= capacity) following[t + w] = true;
                }
            }
            reachable = following;
        }
        for (int t = capacity; t >= 0; t--) {
            if (reachable[t]) return capacity - t;
        }
        return -1;
    }
};

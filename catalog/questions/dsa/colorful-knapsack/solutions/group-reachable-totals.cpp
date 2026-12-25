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
                    int total = t + w;
                    if (total <= capacity) following[total] = true;
                }
            }
            reachable = following;
        }
        for (int best = capacity; best >= 0; best--) {
            if (reachable[best]) return capacity - best;
        }
        return -1;
    }
};

#include <algorithm>
#include <functional>
#include <unordered_map>
#include <vector>
using namespace std;

class Leaderboard {
    unordered_map<int, int> totals;  // player id -> total score

public:
    Leaderboard() {}

    void addScore(int playerId, int score) {
        int before = totals[playerId];  // 0 for a new player
        totals[playerId] = before + score;
    }

    int top(int k) {
        vector<int> ranked;
        for (auto& entry : totals) ranked.push_back(entry.second);
        sort(ranked.begin(), ranked.end(), greater<int>());
        int topSum = 0;
        for (int i = 0; i < k; i++) topSum += ranked[i];
        return topSum;
    }

    void reset(int playerId) {
        totals[playerId] = 0;
    }
};

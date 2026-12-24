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
        vector<int> left;  // a copy, so the real totals stay as they are
        for (auto& entry : totals) left.push_back(entry.second);
        int topSum = 0;
        for (int pick = 0; pick < k; pick++) {
            int best = 0;
            for (int i = 1; i < (int)left.size(); i++) {
                if (left[i] > left[best]) best = i;
            }
            int picked = left[best];
            topSum += picked;
            left[best] = -1;  // used; every real total is at least 0
        }
        return topSum;
    }

    void reset(int playerId) {
        totals[playerId] = 0;
    }
};

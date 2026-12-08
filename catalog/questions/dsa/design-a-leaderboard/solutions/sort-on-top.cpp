#include <algorithm>
#include <functional>
#include <map>
#include <vector>
using namespace std;

class Leaderboard {
    map<int, int> totals;  // player id -> total score

public:
    Leaderboard() {}

    void addScore(int playerId, int score) {
        totals[playerId] += score;
    }

    int top(int k) {
        vector<int> all;
        for (auto& p : totals) all.push_back(p.second);
        sort(all.begin(), all.end(), greater<int>());
        int sum = 0;
        for (int i = 0; i < k; i++) sum += all[i];
        return sum;
    }

    void reset(int playerId) {
        totals[playerId] = 0;
    }
};

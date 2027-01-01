#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> earliestAndLatest(int n, int firstPlayer, int secondPlayer) {
        this->n = n;
        this->firstPlayer = firstPlayer;
        this->secondPlayer = secondPlayer;
        vector<int> row;
        for (int player = 1; player <= n; player++) row.push_back(player);
        pair<int, int> answer = play(row, 1);
        return {answer.first, answer.second};
    }

private:
    int n = 0, firstPlayer = 0, secondPlayer = 0;

    bool isOurs(int player) const { return player == firstPlayer || player == secondPlayer; }

    // The earliest and latest round our two can meet, from this row of players on.
    pair<int, int> play(const vector<int>& row, int roundNumber) {
        int size = row.size();
        vector<int> sure;                  // players who go on whatever happens
        vector<pair<int, int>> openGames;  // games between two other players
        if (size % 2 == 1) sure.push_back(row[size / 2]);
        for (int i = 0; i < size / 2; i++) {
            int front = row[i], back = row[size - 1 - i];
            if (isOurs(front) && isOurs(back)) return {roundNumber, roundNumber};
            if (isOurs(front)) sure.push_back(front);
            else if (isOurs(back)) sure.push_back(back);
            else openGames.push_back({front, back});
        }
        int early = n, late = 0;
        // Each number below 2 ^ openGames.size() picks one winner from each open game, one binary digit a game.
        for (int mix = 0; mix < (1 << openGames.size()); mix++) {
            vector<int> nextRow = sure;
            for (size_t k = 0; k < openGames.size(); k++) {
                int picked = (mix >> k) & 1 ? openGames[k].second : openGames[k].first;
                nextRow.push_back(picked);
            }
            sort(nextRow.begin(), nextRow.end());
            auto [soonest, last] = play(nextRow, roundNumber + 1);
            early = min(early, soonest);
            late = max(late, last);
        }
        return {early, late};
    }
};

#include <vector>
using namespace std;

class Solution {
public:
    int countKnownRanks(int n, vector<int>& winners, vector<int>& losers) {
        int others = n - 1;
        vector<vector<bool>> beats(n, vector<bool>(n, false));
        for (size_t m = 0; m < winners.size(); m++) {
            beats[winners[m]][losers[m]] = true;
        }
        // Each player takes a turn as the middle of a chain: everyone who beats mid also beats everyone mid beats.
        for (int mid = 0; mid < n; mid++) {
            vector<int> beatMid, midBeats;
            for (int q = 0; q < n; q++) {
                if (beats[q][mid]) beatMid.push_back(q);
                if (beats[mid][q]) midBeats.push_back(q);
            }
            for (int i : beatMid) {
                for (int j : midBeats) {
                    beats[i][j] = true;
                }
            }
        }
        int count = 0;
        for (int p = 0; p < n; p++) {
            vector<int> ahead, behind;
            for (int q = 0; q < n; q++) {
                if (beats[q][p]) ahead.push_back(q);
                if (beats[p][q]) behind.push_back(q);
            }
            int linked = ahead.size() + behind.size();
            if (linked == others) count++;
        }
        return count;
    }
};

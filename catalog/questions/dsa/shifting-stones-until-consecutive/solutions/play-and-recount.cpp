#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> stoneMoves(vector<int>& stones) {
        int n = stones.size();
        vector<int> s = stones;
        sort(s.begin(), s.end());

        // Most moves: play the slow game twice, always lifting from the same end.
        int most = 0;
        for (string side : {"left", "right"}) {
            vector<int> line = s;
            int moves = 0;
            while (true) {
                vector<int> stay = side == "left" ? vector<int>(line.begin() + 1, line.end())
                                                  : vector<int>(line.begin(), line.end() - 1);
                unordered_set<int> taken(stay.begin(), stay.end());
                vector<int> free;
                for (int spot = stay.front(); spot < stay.back(); spot++) {
                    if (!taken.count(spot)) free.push_back(spot);
                }
                if (free.empty()) break;
                // The spot nearest the end we lifted from uses up only one free spot.
                int lands = side == "left" ? free.front() : free.back();
                line = stay;
                line.push_back(lands);
                sort(line.begin(), line.end());
                moves++;
            }
            most = max(most, moves);
        }

        // Fewest moves: try the n spots that begin at each stone, counting the stones inside.
        int least = n;
        for (int start : s) {
            int end = start + n - 1;
            vector<int> inside;
            for (int p : s) {
                if (start <= p && p <= end) inside.push_back(p);
            }
            int needed = n - (int)inside.size();
            if (needed == 1 && inside.back() - inside.front() == n - 2) {
                needed = 2;  // the only empty spot is at the end, where one stone alone can't land
            }
            least = min(least, needed);
        }
        return {least, most};
    }
};

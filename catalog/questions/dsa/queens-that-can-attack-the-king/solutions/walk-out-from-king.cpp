#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> queensAttackTheKing(vector<vector<int>>& queens, vector<int>& king) {
        set<pair<int, int>> occupied;
        for (auto& q : queens) occupied.insert({q[0], q[1]});
        int kx = king[0], ky = king[1];
        vector<vector<int>> attackers;
        for (int dx = -1; dx <= 1; dx++) {
            for (int dy = -1; dy <= 1; dy++) {
                if (dx == 0 && dy == 0) continue;
                int x = kx + dx, y = ky + dy;
                while (x >= 0 && x < 8 && y >= 0 && y < 8) {
                    if (occupied.count({x, y})) {
                        attackers.push_back({x, y});
                        break;
                    }
                    x += dx;
                    y += dy;
                }
            }
        }
        return attackers;
    }
};

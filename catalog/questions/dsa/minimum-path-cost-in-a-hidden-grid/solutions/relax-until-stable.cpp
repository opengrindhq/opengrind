#include <map>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(GridMaster& master) {
        const int dx[4] = {-1, 1, 0, 0};
        const int dy[4] = {0, 0, -1, 1};
        const char dir[4] = {'U', 'D', 'L', 'R'};
        const char back[4] = {'D', 'U', 'R', 'L'};
        map<pair<int, int>, int> cost;
        set<pair<int, int>> seen;
        seen.insert({0, 0});
        pair<int, int> target{0, 0};
        bool found = master.isTarget();
        // Each frame: the cell, the next direction to try, and the direction that steps back out.
        struct Frame {
            int x, y, k, from;
        };
        vector<Frame> stack;
        stack.push_back({0, 0, 0, -1});
        while (!stack.empty()) {
            if (stack.back().k == 4) {
                int from = stack.back().from;
                stack.pop_back();
                if (from >= 0) master.move(back[from]);
                continue;
            }
            Frame& f = stack.back();
            int k = f.k++;
            pair<int, int> cell{f.x + dx[k], f.y + dy[k]};
            if (!seen.insert(cell).second) continue;
            if (master.canMove(dir[k])) {
                cost[cell] = master.move(dir[k]);
                if (master.isTarget()) {
                    found = true;
                    target = cell;
                }
                stack.push_back({cell.first, cell.second, 0, k});
            }
        }
        if (!found) return -1;

        // Sweep the mapped cells again and again until a full sweep lowers nothing.
        map<pair<int, int>, int> dist;
        dist[{0, 0}] = 0;
        bool changed = true;
        while (changed) {
            changed = false;
            // A copy, so one sweep offers the costs as they stood when it began.
            vector<pair<pair<int, int>, int>> known(dist.begin(), dist.end());
            for (auto& [at, best] : known) {
                for (int k = 0; k < 4; k++) {
                    pair<int, int> cell{at.first + dx[k], at.second + dy[k]};
                    auto c = cost.find(cell);
                    if (c == cost.end()) continue;
                    int nd = best + c->second;
                    auto d = dist.find(cell);
                    if (d == dist.end() || nd < d->second) {
                        dist[cell] = nd;
                        changed = true;
                    }
                }
            }
        }
        return dist.count(target) ? dist[target] : -1;
    }
};

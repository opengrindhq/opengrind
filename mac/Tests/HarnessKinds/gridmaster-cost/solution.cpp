class Solution {
public:
    int minCost(GridMaster& master) {
        cost[{0, 0}] = 0;
        explore(master, 0, 0);
        if (!found) return -1;
        map<pair<int, int>, int> dist{{{0, 0}, 0}};
        vector<pair<int, int>> queue{{0, 0}};
        for (size_t i = 0; i < queue.size(); i++) {
            auto [x, y] = queue[i];
            for (int k = 0; k < 4; k++) {
                pair<int, int> n{x + dx[k], y + dy[k]};
                auto c = cost.find(n);
                if (c == cost.end()) continue;
                int next = dist[{x, y}] + c->second;
                auto d = dist.find(n);
                if (d == dist.end() || next < d->second) {
                    dist[n] = next;
                    queue.push_back(n);
                }
            }
        }
        return dist.count(target) ? dist[target] : -1;
    }

private:
    const int dx[4] = {-1, 1, 0, 0};
    const int dy[4] = {0, 0, -1, 1};
    const char dir[4] = {'U', 'D', 'L', 'R'};
    const char back[4] = {'D', 'U', 'R', 'L'};
    map<pair<int, int>, int> cost;
    pair<int, int> target;
    bool found = false;

    void explore(GridMaster& master, int x, int y) {
        if (master.isTarget()) {
            target = {x, y};
            found = true;
        }
        for (int k = 0; k < 4; k++) {
            pair<int, int> n{x + dx[k], y + dy[k]};
            if (!cost.count(n) && master.canMove(dir[k])) {
                cost[n] = master.move(dir[k]);
                explore(master, n.first, n.second);
                master.move(back[k]);
            }
        }
    }
};

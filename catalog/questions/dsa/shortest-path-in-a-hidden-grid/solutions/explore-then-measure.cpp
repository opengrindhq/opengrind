class Solution {
public:
    int shortestDistance(GridMaster& master) {
        const int dx[4] = {-1, 0, 1, 0};
        const int dy[4] = {0, 1, 0, -1};
        const char dir[4] = {'U', 'R', 'D', 'L'};
        const char back[4] = {'D', 'L', 'U', 'R'};
        set<pair<int, int>> openCells{{0, 0}};
        set<pair<int, int>> blocked;
        vector<pair<int, int>> targets;
        if (master.isTarget()) targets.push_back({0, 0});
        vector<array<int, 3>> stack;  // row, col, next direction to try
        stack.push_back({0, 0, 0});
        vector<char> returns;  // the move back to the parent of each cell on the stack, except the first
        while (!stack.empty()) {
            if (stack.back()[2] == 4) {
                stack.pop_back();
                if (!returns.empty()) {
                    master.move(returns.back());
                    returns.pop_back();
                }
                continue;
            }
            int k = stack.back()[2]++;
            pair<int, int> cell{stack.back()[0] + dx[k], stack.back()[1] + dy[k]};
            if (openCells.count(cell) || blocked.count(cell)) continue;
            if (master.canMove(dir[k])) {
                master.move(dir[k]);
                openCells.insert(cell);
                if (master.isTarget()) targets.push_back(cell);
                stack.push_back({cell.first, cell.second, 0});
                returns.push_back(back[k]);
            } else {
                blocked.insert(cell);
            }
        }
        if (targets.empty()) return -1;
        map<pair<int, int>, int> dist{{{0, 0}, 0}};
        vector<pair<int, int>> queue{{0, 0}};
        for (size_t i = 0; i < queue.size(); i++) {
            for (int k = 0; k < 4; k++) {
                pair<int, int> next{queue[i].first + dx[k], queue[i].second + dy[k]};
                if (openCells.count(next) && !dist.count(next)) {
                    dist[next] = dist[queue[i]] + 1;
                    queue.push_back(next);
                }
            }
        }
        return dist.count(targets[0]) ? dist[targets[0]] : -1;
    }
};

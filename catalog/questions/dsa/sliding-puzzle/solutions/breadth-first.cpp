#include <algorithm>
#include <map>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int slidingPuzzle(vector<vector<int>>& board) {
        vector<int> start;
        for (auto& row : board)
            for (int v : row) start.push_back(v);
        vector<int> goal = {1, 2, 3, 4, 5, 0};
        // The cells next to each cell, numbered 0 to 5 across the top row and then the bottom row.
        vector<vector<int>> neighbours = {{1, 3}, {0, 2, 4}, {1, 5}, {0, 4}, {1, 3, 5}, {2, 4}};
        map<vector<int>, int> steps;
        queue<vector<int>> pending;
        steps[start] = 0;
        pending.push(start);
        while (!pending.empty()) {
            vector<int> state = pending.front();
            pending.pop();
            if (state == goal) return steps[state];
            int zero = 0;
            while (state[zero] != 0) zero++;
            for (int other : neighbours[zero]) {
                vector<int> next = state;
                swap(next[zero], next[other]);
                if (steps.find(next) == steps.end()) {
                    steps[next] = steps[state] + 1;
                    pending.push(next);
                }
            }
        }
        return -1;
    }
};

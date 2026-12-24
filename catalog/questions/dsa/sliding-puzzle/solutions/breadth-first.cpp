#include <queue>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int slidingPuzzle(vector<vector<int>>& board) {
        // A board is written as six digits: the top row, then the bottom row.
        string start;
        for (auto& row : board)
            for (int tile : row) start += to_string(tile);
        string goal = "123450";
        // The cells next to each cell, numbered 0 to 5 across the top row and then the bottom row.
        vector<vector<int>> neighbours = {{1, 3}, {0, 2, 4}, {1, 5}, {0, 4}, {1, 3, 5}, {2, 4}};
        unordered_map<string, int> steps;
        queue<string> waiting;
        steps[start] = 0;
        waiting.push(start);
        while (!waiting.empty()) {
            string state = waiting.front();
            waiting.pop();
            if (state == goal) return steps[state];
            int zero = state.find('0');
            for (int other : neighbours[zero]) {
                string nxt = state;
                swap(nxt[zero], nxt[other]);
                if (steps.find(nxt) == steps.end()) {
                    steps[nxt] = steps[state] + 1;
                    waiting.push(nxt);
                }
            }
        }
        return -1;
    }
};

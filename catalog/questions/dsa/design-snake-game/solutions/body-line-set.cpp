#include <deque>
#include <set>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class SnakeGame {
    int width, height, score;
    bool over;
    deque<pair<int, int>> food;
    deque<pair<int, int>> body;
    set<pair<int, int>> cells;

public:
    SnakeGame(int width, int height, vector<vector<int>>& food)
        : width(width), height(height), score(0), over(false) {
        for (auto& f : food) this->food.push_back({f[0], f[1]});
        body.push_back({0, 0});
        cells.insert({0, 0});
    }

    int move(string direction) {
        if (over) return -1;
        int dr = 0, dc = 0;
        if (direction == "U") dr = -1;
        else if (direction == "D") dr = 1;
        else if (direction == "L") dc = -1;
        else dc = 1;
        int r = body.front().first + dr, c = body.front().second + dc;
        if (r < 0 || r >= height || c < 0 || c >= width) {
            over = true;
            return -1;
        }
        bool eats = !food.empty() && food.front() == make_pair(r, c);
        if (!eats) {
            pair<int, int> tail = body.back();
            body.pop_back();
            cells.erase(tail);
        }
        if (cells.count({r, c})) {
            over = true;
            return -1;
        }
        body.push_front({r, c});
        cells.insert({r, c});
        if (eats) {
            food.pop_front();
            score++;
        }
        return score;
    }
};

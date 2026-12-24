#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class SnakeGame {
    int width, height, nextFood, score;
    bool over;
    vector<pair<int, int>> food;
    vector<pair<int, int>> body;

public:
    SnakeGame(int width, int height, vector<vector<int>>& food)
        : width(width), height(height), nextFood(0), score(0), over(false) {
        for (auto& f : food) this->food.push_back({f[0], f[1]});
        body.push_back({0, 0});
    }

    int move(string direction) {
        if (over) return -1;
        int dr = 0, dc = 0;
        if (direction == "U") dr = -1;
        else if (direction == "D") dr = 1;
        else if (direction == "L") dc = -1;
        else dc = 1;
        int r = body[0].first + dr, c = body[0].second + dc;
        if (r < 0 || r >= height || c < 0 || c >= width) {
            over = true;
            return -1;
        }
        pair<int, int> head = {r, c};
        bool eats = nextFood < (int)food.size() && food[nextFood] == head;
        vector<pair<int, int>> rest(body.begin(), eats ? body.end() : body.end() - 1);
        if (find(rest.begin(), rest.end(), head) != rest.end()) {
            over = true;
            return -1;
        }
        vector<pair<int, int>> moved = {head};
        moved.insert(moved.end(), rest.begin(), rest.end());
        body = moved;
        if (eats) {
            nextFood++;
            score++;
        }
        return score;
    }
};

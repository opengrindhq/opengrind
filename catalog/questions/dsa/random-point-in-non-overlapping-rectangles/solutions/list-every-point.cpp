#include <random>
#include <vector>
using namespace std;

class Solution {
public:
    Solution(vector<vector<int>>& rects) : rng(random_device{}()) {
        // Every covered point goes into one list, so a uniform choice from the list is a uniform point.
        for (auto& rect : rects) {
            for (int u = rect[0]; u <= rect[2]; u++) {
                for (int v = rect[1]; v <= rect[3]; v++) {
                    points.push_back({u, v});
                }
            }
        }
    }

    vector<int> pick() {
        uniform_int_distribution<size_t> draw(0, points.size() - 1);
        return points[draw(rng)];
    }

private:
    vector<vector<int>> points;
    mt19937 rng;
};

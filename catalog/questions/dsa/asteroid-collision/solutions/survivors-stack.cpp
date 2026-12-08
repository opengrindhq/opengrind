#include <vector>
using namespace std;

class Solution {
public:
    vector<int> asteroidCollision(vector<int>& asteroids) {
        vector<int> survivors;
        for (int asteroid : asteroids) {
            bool alive = true;
            while (alive && asteroid < 0 && !survivors.empty() && survivors.back() > 0) {
                int top = survivors.back();
                if (top < -asteroid) {
                    survivors.pop_back();
                } else if (top == -asteroid) {
                    survivors.pop_back();
                    alive = false;
                } else {
                    alive = false;
                }
            }
            if (alive) survivors.push_back(asteroid);
        }
        return survivors;
    }
};

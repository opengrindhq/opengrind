#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool asteroidsDestroyed(int mass, vector<int>& asteroids) {
        long long current = mass;
        vector<int> remaining;  // positions of the asteroids left
        for (int i = 0; i < (int)asteroids.size(); i++) {
            remaining.push_back(i);
        }
        while (!remaining.empty()) {
            // Look at every asteroid left. Take the largest one the planet can beat right now.
            int best = -1;
            for (int i : remaining) {
                if (asteroids[i] <= current && (best == -1 || asteroids[i] > asteroids[best])) {
                    best = i;
                }
            }
            if (best == -1) {
                return false;
            }
            remaining.erase(find(remaining.begin(), remaining.end(), best));
            current += asteroids[best];
        }
        return true;
    }
};

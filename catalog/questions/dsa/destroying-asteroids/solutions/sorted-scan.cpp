#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool asteroidsDestroyed(int mass, vector<int>& asteroids) {
        vector<int> order = asteroids;
        sort(order.begin(), order.end());
        long long current = mass;
        for (int a : order) {
            if (a > current) {
                return false;
            }
            current += a;
        }
        return true;
    }
};

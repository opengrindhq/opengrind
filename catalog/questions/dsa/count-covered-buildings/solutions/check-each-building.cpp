#include <vector>
using namespace std;

class Solution {
public:
    int countCovered(int n, vector<int>& xs, vector<int>& ys) {
        int count = 0;
        for (size_t i = 0; i < xs.size(); i++) {
            int x = xs[i], y = ys[i];
            bool west = false, east = false, south = false, north = false;
            for (size_t j = 0; j < xs.size(); j++) {
                if (j == i) continue;
                if (ys[j] == y) {
                    if (xs[j] < x) west = true;
                    else east = true;
                } else if (xs[j] == x) {
                    if (ys[j] < y) south = true;
                    else north = true;
                }
            }
            if (west && east && south && north) count++;
        }
        return count;
    }
};

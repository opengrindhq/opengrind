#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int getLastMoment(int n, vector<int>& left, vector<int>& right) {
        // Ants that meet turn around, which is the same as passing through each other: the positions are unchanged.
        vector<pair<int, int>> ants;
        for (int x : left) {
            if (x > 0) ants.push_back({x, -1});
        }
        for (int x : right) {
            if (x < n) ants.push_back({x, 1});
        }
        int last = 0;
        int t = 0;
        while (!ants.empty()) {
            t++;
            vector<pair<int, int>> stillWalking;
            for (auto [x, d] : ants) {
                x += d;
                if ((d == -1 && x == 0) || (d == 1 && x == n)) {
                    last = t;
                } else {
                    stillWalking.push_back({x, d});
                }
            }
            ants = stillWalking;
        }
        return last;
    }
};

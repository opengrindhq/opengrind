#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int getLastMoment(int n, vector<int>& left, vector<int>& right) {
        vector<pair<int, int>> ants;
        for (int x : left) {
            ants.push_back({x, -1});
        }
        for (int x : right) {
            ants.push_back({x, 1});
        }
        sort(ants.begin(), ants.end());
        vector<double> at;  // where each ant is, from left to right
        vector<int> way;    // -1 walks left, 1 walks right
        for (auto& ant : ants) {
            at.push_back(ant.first);
            way.push_back(ant.second);
        }
        int first = 0, last = (int)at.size() - 1;  // the ants still on the plank
        int t = 0;
        while (true) {
            if (at[first] == 0 && way[first] == -1) {
                at[first] = -1;  // it fell off the left end
                first++;
            }
            if (at[last] == n && way[last] == 1) {
                at[last] = -1;  // it fell off the right end
                last--;
            }
            if (first > last) {
                return t;
            }
            // One second is two half steps: ants one apart meet halfway between two positions.
            for (int half = 0; half < 2; half++) {
                for (int i = first; i <= last; i++) {
                    at[i] += way[i] * 0.5;
                }
                for (int i = first; i < last; i++) {
                    if (at[i] == at[i + 1]) {  // they met, so both turn around
                        way[i] = -1;
                        way[i + 1] = 1;
                    }
                }
            }
            t++;
        }
    }
};

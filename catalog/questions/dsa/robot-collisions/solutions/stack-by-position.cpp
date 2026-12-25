#include <algorithm>
#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> survivedRobotsHealths(vector<int>& positions, vector<int>& healths, string directions) {
        int n = positions.size();
        vector<int> health(healths);
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return positions[a] < positions[b]; });
        vector<int> pending;  // indices of right-moving robots still in play; the nearest one is last
        for (int i : order) {
            if (directions[i] == 'R') {
                pending.push_back(i);
                continue;
            }
            // A left-moving robot meets the nearest right-moving robots first.
            while (!pending.empty() && health[i] > 0) {
                int top = pending.back();
                int waiting = health[top], arriving = health[i];
                if (waiting < arriving) {
                    pending.pop_back();
                    health[top] = 0;
                    health[i] = arriving - 1;
                } else if (waiting > arriving) {
                    health[top] = waiting - 1;
                    health[i] = 0;
                } else {
                    pending.pop_back();
                    health[top] = 0;
                    health[i] = 0;
                }
            }
        }
        vector<int> result;
        for (int i = 0; i < n; i++) {
            if (health[i] > 0) result.push_back(health[i]);
        }
        return result;
    }
};

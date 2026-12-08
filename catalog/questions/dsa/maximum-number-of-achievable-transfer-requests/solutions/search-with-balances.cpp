#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumRequests(int n, vector<vector<int>>& requests) {
        vector<int> balance(n, 0);
        int unbalanced = 0, best = 0;
        auto move = [&](int building, int step) {
            int before = balance[building], after = before + step;
            if (before == 0 && after != 0) {
                unbalanced++;
            } else if (before != 0 && after == 0) {
                unbalanced--;
            }
            balance[building] = after;
        };
        function<void(int, int)> search = [&](int index, int granted) {
            if (index == (int)requests.size()) {
                if (unbalanced == 0) {
                    best = max(best, granted);
                }
                return;
            }
            int origin = requests[index][0], target = requests[index][1];
            move(origin, -1);
            move(target, 1);
            search(index + 1, granted + 1);
            move(target, -1);
            move(origin, 1);
            search(index + 1, granted);
        };
        search(0, 0);
        return best;
    }
};

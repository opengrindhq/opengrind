#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTurbulenceSize(vector<int>& arr) {
        int best = 1, up = 1, down = 1;  // longest valid runs ending here: last step rose / fell
        for (size_t i = 1; i < arr.size(); i++) {
            int before = arr[i - 1], now = arr[i];
            if (before < now) {
                int nextUp = down + 1;
                down = 1;
                up = nextUp;
            } else if (before > now) {
                int nextDown = up + 1;
                up = 1;
                down = nextDown;
            } else {
                up = 1;
                down = 1;
            }
            best = max(best, max(up, down));
        }
        return best;
    }
};

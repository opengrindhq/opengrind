#include <initializer_list>
#include <vector>
using namespace std;

class Solution {
public:
    int coinGameWinner(int n, int a, int b) {
        vector<bool> win(n + 1, false);
        for (int m = 1; m <= n; m++) {
            for (int move : {1, a, b}) {
                if (move <= m && !win[m - move]) {
                    win[m] = true;
                    break;
                }
            }
        }
        return win[n] ? 1 : 0;
    }
};

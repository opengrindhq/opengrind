#include <vector>
using namespace std;

class Solution {
public:
    bool divisorGame(int n) {
        vector<bool> wins(n + 1, false);
        for (int number = 2; number <= n; number++) {
            for (int take = 1; take < number; take++) {
                if (number % take == 0) {
                    int left = number - take;
                    if (!wins[left]) {
                        wins[number] = true;
                        break;
                    }
                }
            }
        }
        return wins[n];
    }
};

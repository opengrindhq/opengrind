#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool canWin(string currentState) {
        size_t size = currentState.size();
        vector<int> score = {0, 0};
        for (size_t n = 2; n <= size; n++) {
            vector<bool> reachable(128, false);
            for (size_t i = 0; i + 2 <= n; i++) {
                size_t rest = n - 2 - i;
                int left = score[i];
                int right = score[rest];
                int together = left ^ right;
                reachable[together] = true;
            }
            int value = 0;
            while (reachable[value]) value++;
            score.push_back(value);
        }

        int total = 0;
        size_t block = 0;
        for (char c : currentState) {
            if (c == '+') {
                block++;
            } else {
                int worth = score[block];
                total ^= worth;
                block = 0;
            }
        }
        int worth = score[block];
        total ^= worth;
        return total != 0;
    }
};

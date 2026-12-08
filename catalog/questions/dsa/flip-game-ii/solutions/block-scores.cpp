#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool canWin(string currentState) {
        size_t len = currentState.size();
        vector<int> score(len + 1, 0);
        for (size_t n = 2; n <= len; n++) {
            vector<bool> reachable(128, false);
            for (size_t i = 0; i + 2 <= n; i++) {
                reachable[score[i] ^ score[n - 2 - i]] = true;
            }
            int value = 0;
            while (reachable[value]) value++;
            score[n] = value;
        }

        int total = 0;
        size_t block = 0;
        for (char c : currentState) {
            if (c == '+') {
                block++;
            } else {
                total ^= score[block];
                block = 0;
            }
        }
        total ^= score[block];
        return total != 0;
    }
};

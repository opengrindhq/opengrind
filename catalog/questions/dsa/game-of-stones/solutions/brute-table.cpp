#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> gameOfStones(vector<int>& stones) {
        vector<string> answers;
        for (int n : stones) {
            // win[m]: does the player to move win from a pile of m stones? The empty pile loses.
            vector<bool> win(n + 1, false);
            for (int m = 1; m <= n; m++) {
                vector<int> moves = {1};
                for (int k = 2; k <= m; k += 2) moves.push_back(k);
                for (int k : moves) {
                    if (!win[m - k]) {
                        win[m] = true;
                        break;
                    }
                }
            }
            answers.push_back(win[n] ? "First" : "Second");
        }
        return answers;
    }
};

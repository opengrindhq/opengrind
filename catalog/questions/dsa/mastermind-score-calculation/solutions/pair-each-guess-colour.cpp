#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int mastermindScore(string original, string guess) {
        int n = original.size();
        int score = 0;
        vector<bool> used(n, false); // original positions that already gave 1 point
        for (int i = 0; i < n; i++) {
            int point = 0;
            int partner = -1; // the original position that guess[i] pairs with
            if (original[i] == guess[i]) {
                point = 2;
            } else {
                for (int j = 0; j < n && partner == -1; j++) {
                    if (!used[j] && original[j] != guess[j] && original[j] == guess[i]) {
                        partner = j;
                        used[j] = true;
                        point = 1;
                    }
                }
            }
            score += point;
        }
        return score;
    }
};

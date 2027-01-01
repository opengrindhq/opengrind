#include <string>
using namespace std;

class Solution {
public:
    int mastermindScore(string original, string guess) {
        int n = original.size();
        int score = 0;
        int left[128] = {0}; // free colours in the original, by letter
        for (int i = 0; i < n; i++) {
            if (original[i] == guess[i]) score += 2;
            else left[(int)original[i]]++;
        }
        for (int j = 0; j < n; j++) {
            if (original[j] == guess[j]) continue;
            int want = guess[j];
            int free = left[want];
            if (free > 0) {
                score++;
                left[want]--;
            }
        }
        return score;
    }
};

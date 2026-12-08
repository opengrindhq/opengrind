#include <string>
using namespace std;

class Solution {
public:
    int mastermindScore(string original, string guess) {
        int score = 0;
        int left[256] = {0};
        for (size_t i = 0; i < original.size(); i++) {
            if (original[i] == guess[i]) score += 2;
            else left[(unsigned char)original[i]]++;
        }
        for (size_t i = 0; i < guess.size(); i++) {
            unsigned char g = guess[i];
            if (original[i] != guess[i] && left[g] > 0) {
                score++;
                left[g]--;
            }
        }
        return score;
    }
};

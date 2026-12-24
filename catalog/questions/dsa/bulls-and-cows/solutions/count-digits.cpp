#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string getHint(string secret, string guess) {
        int bulls = 0;
        int secretLeft[10] = {0};
        int guessLeft[10] = {0};
        for (size_t i = 0; i < secret.size(); i++) {
            if (secret[i] == guess[i]) {
                bulls++;
            } else {
                secretLeft[secret[i] - '0']++;
                guessLeft[guess[i] - '0']++;
            }
        }
        int cows = 0;
        for (int d = 0; d < 10; d++) {
            int pairs = min(secretLeft[d], guessLeft[d]); // each pair uses one d from each string
            cows += pairs;
        }
        return to_string(bulls) + "A" + to_string(cows) + "B";
    }
};

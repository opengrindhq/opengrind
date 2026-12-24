#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string getHint(string secret, string guess) {
        int n = secret.size();
        int bulls = 0;
        for (int i = 0; i < n; i++) {
            if (secret[i] == guess[i]) bulls++;
        }
        vector<bool> used(n, false); // secret positions that already made a cow
        int cows = 0;
        for (int i = 0; i < n; i++) {
            int partner = -1; // the secret position that guess[i] pairs with
            if (secret[i] == guess[i]) continue;
            for (int j = 0; j < n && partner == -1; j++) {
                if (!used[j] && secret[j] != guess[j] && secret[j] == guess[i]) {
                    partner = j;
                    used[j] = true;
                    cows++;
                }
            }
        }
        return to_string(bulls) + "A" + to_string(cows) + "B";
    }
};

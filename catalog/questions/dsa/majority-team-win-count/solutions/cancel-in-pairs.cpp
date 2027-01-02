#include <vector>
using namespace std;

class Solution {
public:
    char winningTeam(vector<char>& outcomes) {
        int games = outcomes.size();
        vector<bool> cancelled(games, false);
        for (int i = 0; i < games; i++) {
            char outcome = outcomes[i];
            int partner = 0;
            if (outcome == 'A') {
                // Find the first win of Team B that is not cancelled yet.
                while (partner < games && (outcomes[partner] == 'A' || cancelled[partner])) partner++;
                if (partner == games) return 'A';
                cancelled[partner] = true;
            }
        }
        return 'B';
    }
};

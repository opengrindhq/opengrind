#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string contestBracket(int n) {
        vector<string> units;
        vector<int> strongest;
        for (int team = 1; team <= n; team++) {
            units.push_back(to_string(team));
            strongest.push_back(team);
        }
        while (units.size() > 1) {
            int m = units.size();
            vector<bool> taken(m, false);
            vector<string> matches;
            vector<int> leaders;
            for (int i = 0; i < m / 2; i++) {
                // Read the whole list for the strongest and the weakest unit not taken yet.
                int best = -1;
                int worst = -1;
                for (int k = 0; k < m; k++) {
                    if (taken[k]) continue;
                    if (best == -1 || strongest[k] < strongest[best]) best = k;
                    if (worst == -1 || strongest[k] > strongest[worst]) worst = k;
                }
                taken[best] = true;
                taken[worst] = true;
                string match = "(" + units[best] + "," + units[worst] + ")";
                matches.push_back(match);
                leaders.push_back(strongest[best]);
            }
            units = matches;
            strongest = leaders;
        }
        return units[0];
    }
};

#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string contestBracket(int n) {
        vector<string> units;
        for (int team = 1; team <= n; team++) units.push_back(to_string(team));
        while (units.size() > 1) {
            int m = units.size();
            vector<string> matches;
            for (int i = 0; i < m / 2; i++) {
                int j = m - 1 - i;
                string match = "(" + units[i] + "," + units[j] + ")";
                matches.push_back(match);
            }
            units = matches;
        }
        return units[0];
    }
};

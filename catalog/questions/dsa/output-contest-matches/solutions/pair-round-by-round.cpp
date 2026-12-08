#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string contestBracket(int n) {
        vector<string> teams;
        for (int i = 1; i <= n; i++) teams.push_back(to_string(i));
        while (teams.size() > 1) {
            int m = teams.size();
            vector<string> next;
            for (int i = 0; i < m / 2; i++)
                next.push_back("(" + teams[i] + "," + teams[m - 1 - i] + ")");
            teams = next;
        }
        return teams[0];
    }
};

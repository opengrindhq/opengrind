#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string vowelGalaxies(vector<vector<char>>& universe) {
        map<string, char> letters = {
            {".*./***/*.*", 'A'}, {"***/**./***", 'E'}, {"***/.*./***", 'I'}, {"***/*.*/***", 'O'}, {"*.*/*.*/***", 'U'}};
        int n = universe[0].size();
        vector<string> groups;
        string current;
        int c = 0;
        while (c < n) {
            if (universe[0][c] == '#') {
                if (!current.empty()) {
                    groups.push_back(current);
                    current.clear();
                }
                c++;
            } else {
                string key;
                for (int r = 0; r < 3; r++) {
                    for (int k = 0; k < 3; k++) key += universe[r][c + k];
                    if (r < 2) key += '/';
                }
                current += letters[key];
                c += 3;
            }
        }
        if (!current.empty()) groups.push_back(current);
        string result;
        for (size_t i = 0; i < groups.size(); i++) {
            if (i) result += '#';
            result += groups[i];
        }
        return result;
    }
};

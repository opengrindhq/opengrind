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
            char top = universe[0][c];
            if (top == '#') {
                if (!current.empty()) {
                    groups.push_back(current);
                    current.clear();
                }
                c++;
            } else {
                int last = c + 2;
                string key;
                for (int r = 0; r < 3; r++) {
                    for (int k = c; k <= last; k++) key += universe[r][k];
                    if (r < 2) key += '/';
                }
                current += letters[key];
                c = last + 1;
            }
        }
        if (!current.empty()) groups.push_back(current);
        string answer;
        for (size_t i = 0; i < groups.size(); i++) {
            if (i) answer += '#';
            answer += groups[i];
        }
        return answer;
    }
};

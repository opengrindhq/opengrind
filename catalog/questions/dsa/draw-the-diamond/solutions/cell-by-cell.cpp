#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> drawDiamonds(vector<vector<int>>& cases) {
        vector<string> out;
        for (auto& cs : cases) {
            int r = cs[0], c = cs[1], s = cs[2];
            int edge = s - 1;
            for (int row = 0; row < r; row++) {
                for (int i = 0; i < 2 * s; i++) {
                    int dy = i < s ? s - 1 - i : i - s;
                    string line;
                    for (int cell = 0; cell < c; cell++) {
                        for (int j = 0; j < 2 * s; j++) {
                            int dx = j < s ? s - 1 - j : j - s;
                            int d = dy + dx;
                            if (d < edge) line += 'o';
                            else if (d > edge) line += 'e';
                            else if ((i < s) == (j < s)) line += '/';
                            else line += '\\';
                        }
                    }
                    out.push_back(line);
                }
            }
        }
        return out;
    }
};

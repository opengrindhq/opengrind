#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> drawDiamonds(vector<vector<int>>& cases) {
        vector<string> out;
        for (auto& cs : cases) {
            int r = cs[0], c = cs[1], s = cs[2];
            for (int row = 0; row < r; row++) {
                for (int i = 0; i < 2 * s; i++) {
                    string line;
                    for (int cell = 0; cell < c; cell++)
                        for (int j = 0; j < 2 * s; j++)
                            line += cellChar(i, j, s);
                    out.push_back(line);
                }
            }
        }
        return out;
    }

private:
    char cellChar(int i, int j, int s) {
        int dy = i < s ? s - 1 - i : i - s;
        int dx = j < s ? s - 1 - j : j - s;
        int d = dy + dx;
        if (d < s - 1) return 'o';
        if (d > s - 1) return 'e';
        if (i < s) return j < s ? '/' : '\\';
        return j < s ? '\\' : '/';
    }
};

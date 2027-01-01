#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string vowelGalaxies(vector<vector<char>>& universe) {
        map<string, char> letters = {
            {".*./***/*.*", 'A'}, {"***/**./***", 'E'}, {"***/.*./***", 'I'}, {"***/*.*/***", 'O'}, {"*.*/*.*/***", 'U'}};
        vector<vector<char>> rest = universe;
        string answer;
        bool gap = false;
        while (!rest[0].empty()) {
            int width = rest[0][0] == '#' ? 1 : 3;
            vector<string> piece;
            for (auto& row : rest) {
                piece.push_back(string(row.begin(), row.begin() + width));
                row = vector<char>(row.begin() + width, row.end());
            }
            if (width == 1) {
                gap = true;
            } else {
                if (gap && !answer.empty()) answer += '#';
                gap = false;
                string key = piece[0] + '/' + piece[1] + '/' + piece[2];
                answer += letters[key];
            }
        }
        return answer;
    }
};

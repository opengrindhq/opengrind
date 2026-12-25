#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string shiftingLetters(string s, vector<vector<int>>& shifts) {
        string chars = s;
        for (auto& shift : shifts) {
            int start = shift[0], end = shift[1];
            int step = shift[2] == 1 ? 1 : -1;
            for (int i = start; i <= end; i++) {
                chars[i] = 'a' + (chars[i] - 'a' + step + 26) % 26;
            }
        }
        return chars;
    }
};

#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> diamond(int n) {
        vector<string> lines;
        int width = 2 * n - 1;
        for (int r = 0; r < width; r++) {
            int half = n - 1 - abs(r - (n - 1));
            int length = 2 * half + 1;
            string line(n - 1 - half, ' ');
            for (int j = 0; j < length; j++) line += char('1' + j % 9);
            lines.push_back(line);
        }
        return lines;
    }
};

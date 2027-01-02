#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> diamond(int n) {
        int width = 2 * n - 1;
        int middle = n - 1;
        vector<string> lines;
        for (int r = 0; r < width; r++) {
            int pad = abs(r - middle);
            int half = middle - pad;
            int length = half + 1 + half;
            string line(pad, ' ');
            for (int p = 0; p < length; p++) line += char('1' + p % 9);
            lines.push_back(line);
        }
        return lines;
    }
};

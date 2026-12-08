#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> hollowRectangle(int height, int breadth) {
        vector<string> rows;
        for (int r = 0; r < height; r++) {
            if (r == 0 || r == height - 1 || breadth == 1) {
                rows.push_back(string(breadth, '*'));
            } else {
                rows.push_back("*" + string(breadth - 2, ' ') + "*");
            }
        }
        return rows;
    }
};

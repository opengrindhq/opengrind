#include <vector>
using namespace std;

class Solution {
    // Look along row i, then down column j, for a black pixel other than this one.
    bool isLonely(vector<vector<char>>& picture, int i, int j) {
        int m = picture.size(), n = picture[0].size();
        for (int c = 0; c < n; c++)
            if (c != j && picture[i][c] == 'B') return false;
        for (int r = 0; r < m; r++)
            if (r != i && picture[r][j] == 'B') return false;
        return true;
    }

public:
    int countLonelyPixels(vector<vector<char>>& picture) {
        int m = picture.size(), n = picture[0].size();
        int total = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (picture[i][j] == 'B' && isLonely(picture, i, j)) total++;
        return total;
    }
};

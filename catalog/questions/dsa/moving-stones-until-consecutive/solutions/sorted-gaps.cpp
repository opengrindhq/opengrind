#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> numMovesStones(int a, int b, int c) {
        int v[3] = {a, b, c};
        sort(v, v + 3);
        int x = v[0], y = v[1], z = v[2];
        int most = z - x - 2;
        int least;
        if (z - x == 2) {
            least = 0;
        } else if (y - x <= 2 || z - y <= 2) {
            least = 1;
        } else {
            least = 2;
        }
        return {least, most};
    }
};

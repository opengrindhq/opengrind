#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string kthSmallestPath(vector<int>& destination, int k) {
        vector<vector<long long>> choose(31, vector<long long>(31, 0));
        for (int i = 0; i <= 30; i++) {
            choose[i][0] = 1;
            for (int j = 1; j <= i; j++) {
                choose[i][j] = choose[i - 1][j - 1] + choose[i - 1][j];
            }
        }
        int h = destination[0], v = destination[1];
        long long rest = k;
        string out;
        while (h + v > 0) {
            if (h > 0 && rest <= choose[h - 1 + v][v]) {
                out += 'H';
                h--;
            } else {
                if (h > 0) rest -= choose[h - 1 + v][v];
                out += 'V';
                v--;
            }
        }
        return out;
    }
};

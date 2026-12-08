#include <algorithm>
using namespace std;

class Solution {
public:
    int passThePillow(int n, int time) {
        int cycle = 2 * (n - 1);
        int t = time % cycle;
        return 1 + min(t, cycle - t);
    }
};

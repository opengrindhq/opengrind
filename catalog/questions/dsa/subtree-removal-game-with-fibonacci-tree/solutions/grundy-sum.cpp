#include <vector>
using namespace std;

class Solution {
public:
    bool canAliceWin(int n) {
        if (n <= 2) return false;
        vector<int> value(n);
        value[1] = 1;
        value[2] = 1;
        for (int k = 3; k < n; k++) value[k] = 1 + (value[k - 2] ^ value[k - 1]);
        return (value[n - 2] ^ value[n - 1]) != 0;
    }
};

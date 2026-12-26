#include <vector>
using namespace std;

class Solution {
public:
    bool canAliceWin(int n) {
        if (n == 1) return false;
        vector<int> value(n);
        value[1] = 1;
        for (int k = 2; k < n; k++) value[k] = 1 + (value[k - 2] ^ value[k - 1]);
        return (value[n - 2] ^ value[n - 1]) != 0;
    }
};

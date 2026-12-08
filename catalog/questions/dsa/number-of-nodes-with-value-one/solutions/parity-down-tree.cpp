#include <vector>
using namespace std;

class Solution {
public:
    int countOnes(int n, vector<int>& queries) {
        vector<int> flip(n + 1, 0), value(n + 1, 0);
        for (int q : queries) flip[q] ^= 1;
        int total = 0;
        for (int v = 1; v <= n; v++) {
            value[v] = value[v / 2] ^ flip[v];
            total += value[v];
        }
        return total;
    }
};

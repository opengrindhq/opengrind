#include <vector>
using namespace std;

class Solution {
public:
    int countOnes(int n, vector<int>& queries) {
        vector<int> flip(n + 1, 0), value(n + 1, 0);
        for (int q : queries) flip[q] ^= 1;
        int total = 0;
        for (int v = 1; v <= n; v++) {
            int parent = v / 2;
            value[v] = value[parent] ^ flip[v];
            total += value[v];
        }
        return total;
    }
};

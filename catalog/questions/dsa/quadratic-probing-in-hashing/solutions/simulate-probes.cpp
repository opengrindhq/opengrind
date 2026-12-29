#include <vector>
using namespace std;

class Solution {
public:
    vector<int> quadraticProbeTable(int n, vector<int>& keys) {
        vector<int> table(n, -1);
        for (int x : keys) {
            int home = x % n;
            vector<bool> tried(n, false);
            for (int i = 0; ; i++) {
                int jump = i * i;
                int slot = (home + jump) % n;
                if (tried[slot]) {
                    break;
                }
                tried[slot] = true;
                if (table[slot] == -1) {
                    table[slot] = x;
                    break;
                }
            }
        }
        return table;
    }
};

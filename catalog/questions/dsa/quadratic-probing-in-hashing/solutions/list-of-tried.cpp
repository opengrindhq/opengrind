#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> quadraticProbeTable(int n, vector<int>& keys) {
        vector<int> table(n, -1);
        for (int x : keys) {
            int home = x % n;
            vector<int> tried;
            for (int i = 0; ; i++) {
                int jump = i * i;
                int slot = (home + jump) % n;
                // Reads the whole list of slots this key has tried.
                if (find(tried.begin(), tried.end(), slot) != tried.end()) {
                    break;
                }
                tried.push_back(slot);
                if (table[slot] == -1) {
                    table[slot] = x;
                    break;
                }
            }
        }
        return table;
    }
};

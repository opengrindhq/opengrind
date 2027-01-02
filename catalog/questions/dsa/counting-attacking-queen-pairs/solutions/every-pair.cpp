#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int countAttackingPairs(int n, vector<int>& rows, vector<int>& cols) {
        long long total = 0;
        int m = (int)rows.size();
        for (int i = 0; i < m - 1; i++) {
            for (int j = i + 1; j < m; j++) {
                int down = abs(rows[i] - rows[j]);
                int across = abs(cols[i] - cols[j]);
                if (down == 0 || across == 0 || down == across) total++;
            }
        }
        return (int)(total % 1000000007LL);
    }
};

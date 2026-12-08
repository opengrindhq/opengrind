#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countAtLeast(int n, vector<vector<int>>& ranges, vector<int>& queries) {
        int m = ranges.size();
        vector<int> marks(n + 1, 0);
        for (auto& r : ranges) {
            marks[r[0]]++;
            marks[r[1] + 1]--;
        }
        vector<int> freq(m + 2, 0);
        int coins = 0;
        for (int i = 0; i < n; i++) {
            coins += marks[i];
            freq[coins]++;
        }
        vector<int> atLeast(m + 2, 0);
        for (int x = m; x >= 0; x--) {
            atLeast[x] = atLeast[x + 1] + freq[x];
        }
        vector<int> out;
        for (int x : queries) {
            out.push_back(x <= m ? atLeast[x] : 0);
        }
        return out;
    }
};

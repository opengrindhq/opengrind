#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minRecolors(vector<vector<char>>& grid) {
        int total = 0;
        for (auto& row : grid) {
            int even[26] = {0}, odd[26] = {0};
            int ne = 0, no = 0;
            for (int i = 0; i < (int)row.size(); i++) {
                int k = row[i] - 'A';
                if (i % 2 == 0) { even[k]++; ne++; }
                else { odd[k]++; no++; }
            }
            int best = INT_MAX;
            for (int a = 0; a < 26; a++)
                for (int b = 0; b < 26; b++)
                    if (a != b) best = min(best, (ne - even[a]) + (no - odd[b]));
            total += best;
        }
        return total;
    }
};

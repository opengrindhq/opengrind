#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minRecolors(vector<vector<char>>& grid) {
        int total = 0;
        for (auto& row : grid) {
            int even[26] = {0};  // even[k]: how often color k sits at positions 0, 2, 4, ...
            int odd[26] = {0};   // odd[k]: how often color k sits at positions 1, 3, 5, ...
            int ne = 0, no = 0;
            for (int i = 0; i < (int)row.size(); i++) {
                int k = row[i] - 'A';
                if (i % 2 == 0) { even[k]++; ne++; }
                else { odd[k]++; no++; }
            }
            // The cheapest pair of different colors: first for positions 0, 2, 4, ..., second for the rest.
            int best = INT_MAX, first = 0, second = 0;
            for (int a = 0; a < 26; a++)
                for (int b = 0; b < 26; b++) {
                    int cost = (ne - even[a]) + (no - odd[b]);
                    if (a != b && cost < best) { best = cost; first = a; second = b; }
                }
            total += best;
        }
        return total;
    }
};

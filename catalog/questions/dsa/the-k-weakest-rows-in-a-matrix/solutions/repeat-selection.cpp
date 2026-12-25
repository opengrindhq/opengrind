#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> kWeakestRows(vector<vector<int>>& mat, int k) {
        vector<int> chosen;
        vector<int> remaining;
        for (int i = 0; i < (int)mat.size(); i++) remaining.push_back(i);
        for (int round = 0; round < k; round++) {
            int best = -1, fewest = (int)mat[0].size() + 1;
            for (int i : remaining) {
                int guards = 0;  // every cell of the row, counted again each round
                for (int cell : mat[i]) guards += cell;
                if (guards < fewest) {  // on a tie the earlier row stays
                    best = i;
                    fewest = guards;
                }
            }
            chosen.push_back(best);
            remaining.erase(find(remaining.begin(), remaining.end(), best));
        }
        return chosen;
    }
};

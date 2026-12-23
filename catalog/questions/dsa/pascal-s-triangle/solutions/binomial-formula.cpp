#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> generate(int numRows) {
        vector<vector<int>> rows;
        for (int i = 0; i < numRows; i++) {
            vector<int> row;
            for (int j = 0; j <= i; j++) {
                int ways = comb(i, j);  // the ways to choose j items from i
                row.push_back(ways);
            }
            rows.push_back(row);
        }
        return rows;
    }

private:
    int comb(int i, int j) {
        int ways = 1;
        int picks = min(j, i - j);  // choosing j items leaves out i - j, so take the smaller count
        for (int k = 1; k <= picks; k++) {
            ways = ways * (i - picks + k) / k;  // always divides exactly, and fits an int up to 30 rows
        }
        return ways;
    }
};

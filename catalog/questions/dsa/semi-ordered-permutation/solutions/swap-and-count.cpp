#include <vector>
using namespace std;

class Solution {
public:
    int semiOrderedPermutation(vector<int>& nums) {
        vector<int> row = nums;
        int n = row.size();
        int moves = 0;
        while (row[0] != 1 || row[n - 1] != n) {
            int at, to;
            if (row[0] != 1) {
                at = 0;
                while (row[at] != 1) at++;
                to = at - 1;
            } else {
                at = n - 1;
                while (row[at] != n) at--;
                to = at + 1;
            }
            // The entry next door goes the other way.
            int passed = row[to];
            row[to] = row[at];
            row[at] = passed;
            moves++;
        }
        return moves;
    }
};

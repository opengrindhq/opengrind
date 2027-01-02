#include <vector>
using namespace std;

class Solution {
public:
    int maxFinal(vector<int>& values) {
        vector<int> row = values;
        while (row.size() > 1) {
            // An inner value at position 2 that adds nothing is taken out. Otherwise it joins position 0.
            int taken = row.size() > 3 && row[2] <= 0 ? 2 : 1;
            int joined = row[taken - 1] + row[taken + 1];
            row[taken - 1] = joined;
            row.erase(row.begin() + taken, row.begin() + taken + 2);
        }
        return row[0];
    }
};

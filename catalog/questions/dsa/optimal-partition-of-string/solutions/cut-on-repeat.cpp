#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int partitionString(string s) {
        int pieces = 1;
        vector<bool> seen(26, false);
        for (char letter : s) {
            int k = letter - 'a';
            if (seen[k]) {
                // The letter that repeats opens the next piece, so it goes into the new set.
                pieces++;
                fill(seen.begin(), seen.end(), false);
            }
            seen[k] = true;
        }
        return pieces;
    }
};

#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minSteps(string s, string t) {
        vector<int> counts(26, 0);  // one count for each letter, a to z
        for (char letter : s) {
            int slot = letter - 'a';
            counts[slot]++;  // s has one more of this letter
        }
        for (char letter : t) {
            int slot = letter - 'a';
            counts[slot]--;  // t has one to match it
        }
        return addGaps(counts);
    }

private:
    int addGaps(const vector<int>& counts) {
        int steps = 0;
        for (char letter = 'a'; letter <= 'z'; letter++) {
            int slot = letter - 'a';
            int count = counts[slot];
            if (count != 0) {
                int gap = abs(count);  // append this letter gap times to the string that has fewer
                steps += gap;
            }
        }
        return steps;
    }
};

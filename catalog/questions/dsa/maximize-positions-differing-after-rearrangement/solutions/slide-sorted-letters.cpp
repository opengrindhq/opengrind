#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxDifferingPositions(string s) {
        string row = s;
        sort(row.begin(), row.end());
        int n = (int)row.size();

        // The longest block of equal letters says how far to slide.
        int top = 0;
        int block = 0;
        for (int i = 0; i < n; i++) {
            if (i > 0 && row[i] == row[i - 1]) {
                block++;
            } else {
                block = 1;
            }
            top = max(top, block);
        }

        int changed = 0;
        for (int i = 0; i < n; i++) {
            int source = (i + top) % n;
            char oldLetter = row[i];
            char newLetter = row[source];
            if (newLetter != oldLetter) {
                changed++;
            }
        }
        return changed;
    }
};

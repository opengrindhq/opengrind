#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    char mostFrequentChar(string s) {
        vector<int> counts(128, 0);
        for (char c : s) counts[c]++;
        char best = s[0];
        for (char c : s) {
            if (counts[c] > counts[best]) best = c;
        }
        return best;
    }
};

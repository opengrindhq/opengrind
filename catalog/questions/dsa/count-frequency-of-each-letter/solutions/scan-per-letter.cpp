#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> letterFrequencies(string s) {
        vector<int> counts(26, 0);
        for (int i = 0; i < 26; i++) {
            char letter = 'a' + i;
            // Read the whole string for this one letter.
            for (char ch : s) {
                if (ch == letter) counts[i]++;
            }
        }
        return counts;
    }
};

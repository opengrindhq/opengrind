#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minSteps(string s, string t) {
        vector<int> counts(26, 0);
        for (char ch : s) counts[ch - 'a']++;
        for (char ch : t) counts[ch - 'a']--;
        // Each letter's gap is closed one step at a time, whichever string the step goes into.
        int steps = 0;
        for (int c : counts) steps += abs(c);
        return steps;
    }
};

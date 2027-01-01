#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    // Plays each round as the statement says and stops when a round would empty the string.
    // A deleted letter leaves a '.' in its slot, so every other letter keeps its place.
    string lastNonEmptyString(string s) {
        string left = s;
        while (true) {
            vector<int> dropped;
            for (char letter = 'a'; letter <= 'z'; letter++) {
                size_t at = left.find(letter);
                if (at != string::npos) dropped.push_back((int)at);
            }

            string after = left;
            for (int at : dropped) after[at] = '.';
            if (after.find_first_not_of('.') == string::npos) {
                left.erase(remove(left.begin(), left.end(), '.'), left.end());
                return left;
            }
            left = after;
        }
    }
};

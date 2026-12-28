#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> stringSequence(string target) {
        vector<string> out;
        for (size_t i = 0; i < target.size(); i++) {
            string prefix = target.substr(0, i);
            int steps = target[i] - 'a';
            int presses = 1 + steps;  // one Key 1 press, then one Key 2 press for each step
            for (int j = 0; j < presses; j++) {
                char last = 'a' + j;
                string screen = prefix + last;
                out.push_back(screen);
            }
        }
        return out;
    }
};

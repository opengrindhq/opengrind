#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> generatePossibleNextStates(string currentState) {
        vector<string> states;
        for (size_t i = 0; i + 1 < currentState.size(); i++) {
            if (currentState[i] == '+' && currentState[i + 1] == '+') {
                states.push_back(currentState.substr(0, i) + "--" + currentState.substr(i + 2));
            }
        }
        return states;
    }
};

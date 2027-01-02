#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string capitalOf(vector<string>& states, vector<string>& capitals, string state) {
        unordered_map<string, string> lookup;
        for (size_t i = 0; i < states.size(); i++) {
            lookup[states[i]] = capitals[i];
        }
        string capital = lookup[state];
        return capital;
    }
};

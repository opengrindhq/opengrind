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
            for (int j = 0; j <= steps; j++) {
                out.push_back(prefix + char('a' + j));
            }
        }
        return out;
    }
};

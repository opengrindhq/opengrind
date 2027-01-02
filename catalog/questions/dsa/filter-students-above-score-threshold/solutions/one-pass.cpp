#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> studentsAboveCutoff(vector<string>& names, vector<int>& scores) {
        vector<string> kept;
        for (size_t i = 0; i < names.size(); i++) {
            const string& name = names[i];
            int score = scores[i];
            if (score > 80) kept.push_back(name);
        }
        return kept;
    }
};

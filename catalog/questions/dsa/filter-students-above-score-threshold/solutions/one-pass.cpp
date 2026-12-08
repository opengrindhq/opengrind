#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> studentsAboveCutoff(vector<string>& names, vector<int>& scores) {
        vector<string> out;
        for (size_t i = 0; i < names.size(); i++) {
            if (scores[i] > 80) out.push_back(names[i]);
        }
        return out;
    }
};

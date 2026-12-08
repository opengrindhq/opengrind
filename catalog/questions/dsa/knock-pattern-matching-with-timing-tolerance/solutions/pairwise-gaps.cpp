#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string checkKnocks(vector<int>& pattern, vector<int>& knocks, int tolerance) {
        if (knocks.size() != pattern.size() + 1) return "deny";
        for (size_t i = 0; i < pattern.size(); i++) {
            int gap = knocks[i + 1] - knocks[i];
            if (abs(gap - pattern[i]) > tolerance) return "deny";
        }
        return "unlock";
    }
};

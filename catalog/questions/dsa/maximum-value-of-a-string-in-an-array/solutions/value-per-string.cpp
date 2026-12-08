#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumValue(vector<string>& strs) {
        int best = 0;
        for (const string& s : strs) {
            bool digitsOnly = all_of(s.begin(), s.end(), [](char c) { return c >= '0' && c <= '9'; });
            int value = digitsOnly ? stoi(s) : (int)s.size();
            best = max(best, value);
        }
        return best;
    }
};

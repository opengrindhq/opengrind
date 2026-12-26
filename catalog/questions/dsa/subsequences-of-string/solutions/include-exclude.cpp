#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> subsequences(string s) {
        vector<string> result;
        string chosen;
        build(s, 0, chosen, result);
        return result;
    }

private:
    void build(const string& s, int i, string& chosen, vector<string>& result) {
        if (i == (int)s.size()) {
            if (!chosen.empty()) result.push_back(chosen);
            return;
        }
        build(s, i + 1, chosen, result); // drop this letter
        chosen.push_back(s[i]); // keep this letter
        build(s, i + 1, chosen, result);
        chosen.pop_back(); // take it back off
    }
};

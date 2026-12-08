#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> allPermutations(string s) {
        vector<bool> used(s.size(), false);
        string chosen;
        vector<string> out;
        build(s, used, chosen, out);
        return out;
    }

    void build(const string& s, vector<bool>& used, string& chosen, vector<string>& out) {
        if (chosen.size() == s.size()) {
            out.push_back(chosen);
            return;
        }
        for (size_t i = 0; i < s.size(); i++) {
            if (used[i]) continue;
            used[i] = true;
            chosen.push_back(s[i]);
            build(s, used, chosen, out);
            chosen.pop_back();
            used[i] = false;
        }
    }
};

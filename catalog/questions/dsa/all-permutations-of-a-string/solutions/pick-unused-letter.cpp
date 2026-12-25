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
        size_t position = chosen.size(); // the position this call fills
        if (position == s.size()) {
            string word = chosen;
            out.push_back(word);
            return;
        }
        for (size_t i = 0; i < s.size(); i++) {
            if (used[i]) continue;
            used[i] = true;
            chosen.push_back(s[i]);
            build(s, used, chosen, out);
            // Taken back, so the next piece starts from the same word. Only the pictures read this variable.
            char taken = chosen.back();
            chosen.pop_back();
            used[i] = false;
        }
    }
};

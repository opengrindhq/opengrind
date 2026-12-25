#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool equationsPossible(vector<string>& equations) {
        vector<int> label(26);
        for (int i = 0; i < 26; i++) label[i] = i;
        bool changed = true;
        while (changed) {
            changed = false;
            for (const string& eq : equations) {
                if (eq[1] != '=') continue;
                int x = eq[0] - 'a', y = eq[3] - 'a';
                if (label[x] != label[y]) {
                    int newLabel = label[x], oldLabel = label[y];
                    for (int& value : label) {
                        if (value == oldLabel) value = newLabel;  // the whole group moves
                    }
                    changed = true;
                }
            }
        }
        for (const string& eq : equations) {
            if (eq[1] == '!') {
                int x = eq[0] - 'a', y = eq[3] - 'a';
                int labelX = label[x], labelY = label[y];
                if (labelX == labelY) return false;
            }
        }
        return true;
    }
};

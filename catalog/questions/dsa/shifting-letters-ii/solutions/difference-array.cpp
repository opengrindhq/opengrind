#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string shiftingLetters(string s, vector<vector<int>>& shifts) {
        int n = s.size();
        vector<int> changes(n + 1, 0);
        for (auto& shift : shifts) {
            int step = shift[2] == 1 ? 1 : -1;
            changes[shift[0]] += step;
            changes[shift[1] + 1] -= step;
        }
        string out = s;
        int net = 0;
        for (int i = 0; i < n; i++) {
            net += changes[i];
            int letter = ((s[i] - 'a' + net) % 26 + 26) % 26;
            out[i] = 'a' + letter;
        }
        return out;
    }
};

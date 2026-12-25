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
            int start = shift[0];
            int past = shift[1] + 1; // the first letter after the range
            changes[start] += step;
            changes[past] -= step;
        }
        string out = s;
        int net = 0;
        for (int i = 0; i < n; i++) {
            net += changes[i];
            int place = s[i] - 'a';
            int moved = place + net;
            int letter = (moved % 26 + 26) % 26; // % can be negative here, so add 26 and wrap again
            out[i] = 'a' + letter;
        }
        return out;
    }
};

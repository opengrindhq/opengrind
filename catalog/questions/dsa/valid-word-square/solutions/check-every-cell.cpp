#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool validWordSquare(vector<string>& words) {
        int n = (int)words.size();
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < (int)words[i].size(); j++) {
                char letter = words[i][j];
                // The partner is letter i of word j. That word may be missing, or too short.
                if (j >= n || i >= (int)words[j].size()) return false;
                char partner = words[j][i];
                if (partner != letter) return false;
            }
        }
        return true;
    }
};

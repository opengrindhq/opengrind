#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool validWordSquare(vector<string>& words) {
        int n = (int)words.size();
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < (int)words[i].size(); j++) {
                if (j >= n || i >= (int)words[j].size() || words[j][i] != words[i][j]) return false;
            }
        }
        return true;
    }
};

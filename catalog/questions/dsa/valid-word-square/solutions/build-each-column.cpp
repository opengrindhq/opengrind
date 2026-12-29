#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool validWordSquare(vector<string>& words) {
        int n = (int)words.size();
        for (int k = 0; k < n; k++) {
            const string& row = words[k];
            string column;
            for (const string& word : words) {
                if (k < (int)word.size()) column += word[k];
            }
            if (column != row) return false;
        }
        return true;
    }
};

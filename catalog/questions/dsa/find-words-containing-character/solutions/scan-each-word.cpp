#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findWordsContaining(vector<string>& words, char x) {
        vector<int> found;
        for (int i = 0; i < (int)words.size(); i++) {
            if (words[i].find(x) != string::npos) found.push_back(i);
        }
        return found;
    }
};

#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int sparseSearch(vector<string>& words, string target) {
        for (int i = 0; i < (int)words.size(); i++) {
            const string& word = words[i];
            if (word == target) return i;
        }
        return -1;
    }
};

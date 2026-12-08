#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countCharacters(vector<string>& words, string chars) {
        vector<int> available(26, 0);
        for (char c : chars) available[c - 'a']++;
        int total = 0;
        for (const string& word : words) {
            vector<int> needed(26, 0);
            for (char c : word) needed[c - 'a']++;
            bool spelled = true;
            for (int k = 0; k < 26; k++) {
                if (needed[k] > available[k]) {
                    spelled = false;
                    break;
                }
            }
            if (spelled) total += (int)word.size();
        }
        return total;
    }
};

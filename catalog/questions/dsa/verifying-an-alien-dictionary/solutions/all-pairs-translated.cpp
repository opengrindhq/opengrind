#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isAlienSorted(vector<string>& words, string order) {
        int position[26];
        for (int i = 0; i < 26; i++) {
            position[order[i] - 'a'] = i;
        }
        vector<vector<int>> keys;
        for (const string& word : words) {
            vector<int> key;
            for (char ch : word) key.push_back(position[ch - 'a']);
            keys.push_back(key);
        }
        for (size_t i = 0; i < keys.size(); i++) {
            for (size_t j = i + 1; j < keys.size(); j++) {
                // Vectors compare place by place, and a shorter prefix comes first.
                if (keys[i] > keys[j]) return false;
            }
        }
        return true;
    }
};

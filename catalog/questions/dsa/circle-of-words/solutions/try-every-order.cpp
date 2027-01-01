#include <vector>
#include <string>
using namespace std;

class Solution {
    bool extend(const vector<string>& words, vector<bool>& used, const string& word, int placed) {
        char last = word.back();
        if (placed == (int)words.size())
            return last == words[0].front();  // the line must join back to its start
        for (size_t i = 0; i < words.size(); i++) {
            const string& following = words[i];
            if (!used[i] && following.front() == last) {
                used[i] = true;
                if (extend(words, used, following, placed + 1)) return true;
                used[i] = false;
            }
        }
        return false;
    }

public:
    bool canFormCircle(vector<string>& words) {
        vector<bool> used(words.size(), false);
        used[0] = true;
        return extend(words, used, words[0], 1);
    }
};

#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int numMatchingSubseq(string s, vector<string>& words) {
        // waiting[c]: (word index, how many letters matched so far) for each word that needs the letter c next.
        vector<vector<pair<int, int>>> waiting(26);
        for (int w = 0; w < (int)words.size(); w++) {
            waiting[words[w][0] - 'a'].push_back({w, 0});
        }
        int count = 0;
        for (char ch : s) {
            vector<pair<int, int>> moving;
            moving.swap(waiting[ch - 'a']);
            for (auto &item : moving) {
                int w = item.first;
                int matched = item.second + 1;
                if (matched == (int)words[w].size()) {
                    count++;
                } else {
                    waiting[words[w][matched] - 'a'].push_back({w, matched});
                }
            }
        }
        return count;
    }
};

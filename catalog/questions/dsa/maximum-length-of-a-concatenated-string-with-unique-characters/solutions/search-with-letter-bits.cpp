#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxLength(vector<string>& arr) {
        vector<pair<int, int>> words;
        for (const string& w : arr) {
            int bits = 0;
            bool ok = true;
            for (char ch : w) {
                int bit = 1 << (ch - 'a');
                if (bits & bit) {
                    ok = false;
                    break;
                }
                bits |= bit;
            }
            if (ok) words.push_back({bits, (int)w.size()});
        }
        best = 0;
        search(words, 0, 0, 0);
        return best;
    }

private:
    int best = 0;

    void search(const vector<pair<int, int>>& words, int start, int used, int total) {
        if (total > best) best = total;
        for (int j = start; j < (int)words.size(); j++) {
            if ((used & words[j].first) == 0) {
                search(words, j + 1, used | words[j].first, total + words[j].second);
            }
        }
    }
};

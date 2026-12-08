#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class WordFilter {
    unordered_map<string, int> best;

public:
    WordFilter(vector<string>& words) {
        for (int i = 0; i < (int)words.size(); i++) {
            const string& w = words[i];
            int n = (int)w.size();
            for (int a = 1; a <= n; a++) {
                for (int b = 1; b <= n; b++) {
                    // Words come in index order, so the latest store for a key keeps the largest index.
                    best[w.substr(0, a) + "#" + w.substr(n - b)] = i;
                }
            }
        }
    }

    int f(string pref, string suff) {
        auto it = best.find(pref + "#" + suff);
        return it == best.end() ? -1 : it->second;
    }
};

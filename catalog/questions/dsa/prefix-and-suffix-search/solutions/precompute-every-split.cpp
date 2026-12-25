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
                string prefix = w.substr(0, a);
                for (int b = 1; b <= n; b++) {
                    string suffix = w.substr(n - b);
                    // Words come in index order, so the latest store for a key keeps the largest index.
                    best[prefix + "#" + suffix] = i;
                }
            }
        }
    }

    int f(string pref, string suff) {
        auto it = best.find(pref + "#" + suff);
        return it == best.end() ? -1 : it->second;
    }
};

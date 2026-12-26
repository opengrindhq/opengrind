#include <string>
#include <vector>
using namespace std;

class WordFilter {
    vector<string> words;

public:
    WordFilter(vector<string>& words) : words(words) {}

    int f(string pref, string suff) {
        int best = -1;
        for (int i = 0; i < (int)words.size(); i++) {
            const string& w = words[i];
            bool starts = w.size() >= pref.size() && w.compare(0, pref.size(), pref) == 0;
            bool ends = w.size() >= suff.size() && w.compare(w.size() - suff.size(), suff.size(), suff) == 0;
            if (starts && ends) {
                best = i; // words come in index order, so a later fit is a larger index
            }
        }
        return best;
    }
};

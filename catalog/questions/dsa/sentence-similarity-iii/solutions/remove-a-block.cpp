#include <sstream>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool areSentencesSimilar(string sentence1, string sentence2) {
        vector<string> a = words(sentence1);
        vector<string> b = words(sentence2);
        if (a.size() > b.size()) swap(a, b);
        // b is the longer list. Cutting one run of words out of it must leave a.
        int n = b.size();
        for (int i = 0; i <= n; i++) {
            for (int j = i; j <= n; j++) {
                vector<string> kept(b.begin(), b.begin() + i);
                kept.insert(kept.end(), b.begin() + j, b.end());
                if (kept == a) return true;
            }
        }
        return false;
    }

private:
    vector<string> words(const string& s) {
        vector<string> out;
        istringstream in(s);
        string w;
        while (in >> w) out.push_back(w);
        return out;
    }
};

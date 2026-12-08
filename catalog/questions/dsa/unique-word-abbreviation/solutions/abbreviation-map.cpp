#include <set>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class ValidWordAbbr {
    unordered_map<string, set<string>> wordsByAbbr;

    static string abbreviate(const string& word) {
        if (word.size() <= 2) return word;
        return word.substr(0, 1) + to_string(word.size() - 2) + word.back();
    }

public:
    ValidWordAbbr(vector<string>& dictionary) {
        for (const string& w : dictionary) wordsByAbbr[abbreviate(w)].insert(w);
    }

    bool isUnique(string word) {
        auto it = wordsByAbbr.find(abbreviate(word));
        if (it == wordsByAbbr.end()) return true;
        const set<string>& group = it->second;
        return group.size() == 1 && *group.begin() == word;
    }
};

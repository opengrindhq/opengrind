#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class ValidWordAbbr {
    unordered_map<string, unordered_set<string>> wordsByAbbr;

    static string abbreviate(const string& word) {
        if (word.size() <= 2) return word;
        return word.substr(0, 1) + to_string(word.size() - 2) + word.back();
    }

public:
    ValidWordAbbr(vector<string>& dictionary) {
        for (const string& w : dictionary) {
            string key = abbreviate(w);
            wordsByAbbr[key].insert(w);
        }
    }

    bool isUnique(string word) {
        string key = abbreviate(word);
        auto it = wordsByAbbr.find(key);
        if (it == wordsByAbbr.end()) return true;
        const unordered_set<string>& group = it->second;
        return group.size() == 1 && *group.begin() == word;
    }
};

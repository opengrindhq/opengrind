#include <string>
#include <vector>
using namespace std;

class ValidWordAbbr {
    vector<string> words;

    static string abbreviate(const string& word) {
        if (word.size() <= 2) return word;
        return word.substr(0, 1) + to_string(word.size() - 2) + word.back();
    }

public:
    ValidWordAbbr(vector<string>& dictionary) : words(dictionary) {}

    bool isUnique(string word) {
        string target = abbreviate(word);
        for (const string& w : words) {
            string key = abbreviate(w);
            if (key == target && w != word) return false;
        }
        return true;
    }
};

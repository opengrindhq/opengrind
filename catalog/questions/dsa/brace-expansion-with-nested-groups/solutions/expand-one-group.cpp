#include <set>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
    set<string> words;

    void expand(const string& current) {
        size_t close = current.find('}');
        if (close == string::npos) {
            words.insert(current);
            return;
        }
        // The nearest opening brace before the first closing one: nothing is nested between them.
        size_t start = current.rfind('{', close);
        stringstream options(current.substr(start + 1, close - start - 1));
        string option;
        while (getline(options, option, ',')) {
            expand(current.substr(0, start) + option + current.substr(close + 1));
        }
    }

public:
    vector<string> expandBraces(string expression) {
        words.clear();
        expand(expression);
        return vector<string>(words.begin(), words.end());
    }
};

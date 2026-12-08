#include <algorithm>
#include <map>
#include <string>
#include <vector>
using namespace std;

class AutocompleteSystem {
public:
    AutocompleteSystem(vector<string>& sentences, vector<int>& times) {
        for (size_t i = 0; i < sentences.size(); i++) counts[sentences[i]] = times[i];
    }

    vector<string> input(char c) {
        if (c == '#') {
            counts[typed] += 1;
            typed.clear();
            return {};
        }
        typed += c;
        vector<string> matches;
        for (const auto& entry : counts) {
            if (entry.first.compare(0, typed.size(), typed) == 0) matches.push_back(entry.first);
        }
        sort(matches.begin(), matches.end(), [this](const string& a, const string& b) {
            if (counts.at(a) != counts.at(b)) return counts.at(a) > counts.at(b);
            return a < b;
        });
        if (matches.size() > 3) matches.resize(3);
        return matches;
    }

private:
    map<string, int> counts;
    string typed;
};

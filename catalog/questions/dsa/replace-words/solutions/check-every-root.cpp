#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string replaceWords(vector<string>& dictionary, string sentence) {
        string out;
        stringstream words(sentence);
        string word;
        while (getline(words, word, ' ')) {
            const string* best = nullptr;
            for (const string& root : dictionary) {
                if (root.size() > word.size()) continue;
                bool matched = true;
                for (size_t i = 0; i < root.size(); i++) {
                    if (word[i] != root[i]) {
                        matched = false;
                        break;
                    }
                }
                if (matched && (best == nullptr || root.size() < best->size())) best = &root;
            }
            if (!out.empty()) out += ' ';
            out += best != nullptr ? *best : word;
        }
        return out;
    }
};

#include <sstream>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> countWords(string s) {
        unordered_map<string, int> counts;
        istringstream in(s);
        string word;
        while (in >> word) {
            counts[word]++;
        }
        vector<string> out;
        for (const auto& [w, n] : counts) {
            out.push_back(w + " " + to_string(n));
        }
        return out;
    }
};

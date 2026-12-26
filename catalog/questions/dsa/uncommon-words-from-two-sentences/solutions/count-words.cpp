#include <sstream>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> uncommonFromSentences(string s1, string s2) {
        stringstream joined(s1 + " " + s2);  // one list, so both sentences share one count
        vector<string> words;
        string next;
        while (joined >> next) words.push_back(next);
        unordered_map<string, int> counts;
        for (const string& word : words) counts[word]++;
        vector<string> result;
        for (const auto& [word, count] : counts) {
            if (count == 1) result.push_back(word);
        }
        return result;
    }
};

#include <sstream>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> uncommonFromSentences(string s1, string s2) {
        unordered_map<string, int> counts;
        stringstream words(s1 + " " + s2);
        string word;
        while (words >> word) counts[word]++;
        vector<string> result;
        for (auto& entry : counts) {
            if (entry.second == 1) result.push_back(entry.first);
        }
        return result;
    }
};

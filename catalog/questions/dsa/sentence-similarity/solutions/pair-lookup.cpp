#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool areSentencesSimilar(vector<string>& sentence1, vector<string>& sentence2, vector<vector<string>>& similarPairs) {
        if (sentence1.size() != sentence2.size()) return false;
        // Words hold only letters, so a space joins two of them safely.
        unordered_set<string> similar;
        for (auto& listed : similarPairs) {
            const string& x = listed[0];
            const string& y = listed[1];
            similar.insert(x + " " + y);
            similar.insert(y + " " + x);
        }
        for (size_t i = 0; i < sentence1.size(); i++) {
            const string& a = sentence1[i];
            const string& b = sentence2[i];
            string pair = a + " " + b;
            if (a != b && !similar.count(pair)) return false;
        }
        return true;
    }
};

#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> wordSubsets(vector<string>& words1, vector<string>& words2) {
        vector<string> out;
        for (const string& a : words1) {
            unordered_map<char, int> have;  // letter -> how many copies a has
            for (char ch : a) have[ch]++;
            bool ok = true;
            for (const string& b : words2) {
                unordered_map<char, int> need;
                for (char ch : b) need[ch]++;
                for (auto [letter, asks] : need) {
                    int has = have.count(letter) ? have[letter] : 0;
                    if (has < asks) {
                        ok = false;  // b is not a part of a
                        break;
                    }
                }
                if (!ok) break;
            }
            if (ok) out.push_back(a);
        }
        return out;
    }
};

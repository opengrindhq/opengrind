#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasOneCharDifference(vector<string>& strings) {
        vector<string> unique;
        unordered_set<string> added;
        for (const string& word : strings) {
            if (added.insert(word).second) unique.push_back(word);
        }
        for (size_t a = 0; a < unique.size(); a++) {
            for (size_t b = a + 1; b < unique.size(); b++) {
                const string& first = unique[a];
                const string& second = unique[b];
                int differences = 0;
                for (size_t i = 0; i < first.size(); i++) {
                    if (first[i] != second[i]) differences++;
                }
                if (differences == 1) return true;
            }
        }
        return false;
    }
};

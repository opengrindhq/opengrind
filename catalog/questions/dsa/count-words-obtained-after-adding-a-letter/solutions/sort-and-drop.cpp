#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int wordCount(vector<string>& startWords, vector<string>& targetWords) {
        unordered_set<string> starts;
        for (string word : startWords) {
            sort(word.begin(), word.end());
            starts.insert(word);
        }
        int count = 0;
        for (const string& word : targetWords) {
            for (int i = 0; i < (int)word.size(); i++) {
                string left = word.substr(0, i) + word.substr(i + 1);
                string rest = left;
                sort(rest.begin(), rest.end());
                if (starts.count(rest)) {
                    count++;
                    break;
                }
            }
        }
        return count;
    }
};

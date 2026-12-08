#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> removeAnagrams(vector<string>& words) {
        vector<string> result;
        string lastKey;
        for (const string& word : words) {
            string key = word;
            sort(key.begin(), key.end());
            if (result.empty() || key != lastKey) {
                result.push_back(word);
                lastKey = key;
            }
        }
        return result;
    }
};

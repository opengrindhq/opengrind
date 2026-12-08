#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string oddString(vector<string>& words) {
        vector<vector<int>> keys;
        map<vector<int>, int> counts;
        for (const string& w : words) {
            vector<int> key;
            for (size_t i = 0; i + 1 < w.size(); i++) {
                key.push_back(w[i + 1] - w[i]);
            }
            counts[key]++;
            keys.push_back(key);
        }
        for (size_t i = 0; i < words.size(); i++) {
            if (counts[keys[i]] == 1) return words[i];
        }
        return "";
    }
};

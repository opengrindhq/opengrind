#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int numSpecialEquivGroups(vector<string>& words) {
        unordered_set<string> keys;
        for (const string& word : words) {
            string even, odd;
            for (size_t i = 0; i < word.size(); i++) {
                (i % 2 == 0 ? even : odd) += word[i];
            }
            sort(even.begin(), even.end());
            sort(odd.begin(), odd.end());
            string key = even + "|" + odd;
            keys.insert(key);
        }
        return (int)keys.size();
    }
};

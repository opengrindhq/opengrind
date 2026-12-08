#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minExtraChar(string s, vector<string>& dictionary) {
        unordered_set<string> words(dictionary.begin(), dictionary.end());
        int n = s.size();
        vector<int> fewest(n + 1, 0);
        for (int i = 1; i <= n; i++) {
            fewest[i] = fewest[i - 1] + 1;
            for (int start = 0; start < i; start++) {
                if (words.count(s.substr(start, i - start))) {
                    fewest[i] = min(fewest[i], fewest[start]);
                }
            }
        }
        return fewest[n];
    }
};

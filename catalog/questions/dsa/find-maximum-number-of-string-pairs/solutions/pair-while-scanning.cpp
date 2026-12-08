#include <set>
#include <string>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maximumNumberOfStringPairs(vector<string>& words) {
        set<string> waiting;
        int pairs = 0;
        for (const string& word : words) {
            string reverse(word.rbegin(), word.rend());
            if (waiting.count(reverse)) {
                waiting.erase(reverse);
                pairs++;
            } else {
                waiting.insert(word);
            }
        }
        return pairs;
    }
};

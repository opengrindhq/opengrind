#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long distinctNames(vector<string>& ideas) {
        // Group the ideas by first letter; each group holds the tails (the rest of each word).
        vector<unordered_set<string>> groups(26);
        for (const string& word : ideas) {
            groups[word[0] - 'a'].insert(word.substr(1));
        }
        long long total = 0;
        for (int a = 0; a < 26; a++) {
            for (int b = 0; b < 26; b++) {
                if (a == b || groups[a].empty() || groups[b].empty()) {
                    continue;
                }
                // A tail in both groups turns its word into a listed word, so it is not free.
                long long shared = 0;
                for (const string& tail : groups[a]) {
                    if (groups[b].count(tail)) {
                        shared++;
                    }
                }
                long long freeA = (long long)groups[a].size() - shared;
                long long freeB = (long long)groups[b].size() - shared;
                long long count = freeA * freeB;
                total += count;
            }
        }
        return total;
    }
};

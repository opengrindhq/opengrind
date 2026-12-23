#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findAllConcatenatedWordsInADict(vector<string>& words) {
        unordered_set<string> pool(words.begin(), words.end());
        vector<string> result;
        for (const string& w : words) {
            if (canBuild(w, w, pool)) result.push_back(w);
        }
        return result;
    }

private:
    // Can rest be cut into listed words, none of them whole itself?
    bool canBuild(const string& rest, const string& whole, const unordered_set<string>& pool) {
        if (rest.empty()) return true;
        for (size_t end = 1; end <= rest.size(); end++) {
            string piece = rest.substr(0, end);
            if (piece != whole && pool.count(piece) && canBuild(rest.substr(end), whole, pool)) {
                return true;
            }
        }
        return false;
    }
};

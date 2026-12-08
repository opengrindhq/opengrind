#include <algorithm>
#include <set>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

static bool isPalin(const string& t) {
    return equal(t.begin(), t.end(), t.rbegin());
}

static string reversedCopy(const string& t) {
    return string(t.rbegin(), t.rend());
}

class Solution {
public:
    vector<vector<int>> palindromePairs(vector<string>& words) {
        unordered_map<string, int> index;
        for (int i = 0; i < (int)words.size(); i++) {
            index[words[i]] = i;
        }
        set<pair<int, int>> found;
        for (int i = 0; i < (int)words.size(); i++) {
            const string& w = words[i];
            for (int p = 0; p <= (int)w.size(); p++) {
                string left = w.substr(0, p);
                string right = w.substr(p);
                if (isPalin(right)) {
                    auto it = index.find(reversedCopy(left));
                    if (it != index.end() && it->second != i) {
                        found.insert({i, it->second});
                    }
                }
                if (isPalin(left)) {
                    auto it = index.find(reversedCopy(right));
                    if (it != index.end() && it->second != i) {
                        found.insert({it->second, i});
                    }
                }
            }
        }
        vector<vector<int>> out;
        for (const auto& pr : found) {
            out.push_back({pr.first, pr.second});
        }
        return out;
    }
};

#include <algorithm>
#include <set>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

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
                string left = w.substr(0, p), right = w.substr(p);
                string leftBack(left.rbegin(), left.rend());
                string rightBack(right.rbegin(), right.rend());
                if (right == rightBack) {
                    auto after = index.find(leftBack);
                    if (after != index.end() && after->second != i) {
                        found.insert({i, after->second});
                    }
                }
                if (left == leftBack) {
                    auto before = index.find(rightBack);
                    if (before != index.end() && before->second != i) {
                        found.insert({before->second, i});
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

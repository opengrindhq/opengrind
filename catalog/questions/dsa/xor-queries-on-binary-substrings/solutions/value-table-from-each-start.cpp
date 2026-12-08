#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> substringXorQueries(string s, vector<vector<int>>& queries) {
        // A value below 2^30 needs at most 30 binary digits, so only substrings up to 30 characters matter.
        unordered_map<long long, pair<int, int>> found;  // value -> shortest span, earliest start first
        int n = s.size();
        for (int start = 0; start < n; start++) {
            long long value = 0;
            for (int end = start; end < n && end < start + 30; end++) {
                value = value * 2 + (s[end] == '1' ? 1 : 0);
                auto it = found.find(value);
                if (it == found.end() || end - start < it->second.second - it->second.first) {
                    found[value] = {start, end};
                }
            }
        }
        vector<vector<int>> answers;
        for (auto& q : queries) {
            auto it = found.find((long long)q[0] ^ q[1]);
            if (it == found.end()) answers.push_back({-1, -1});
            else answers.push_back({it->second.first, it->second.second});
        }
        return answers;
    }
};

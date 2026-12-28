#include <algorithm>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> substringXorQueries(string s, vector<vector<int>>& queries) {
        const int longest = 30;  // a value below 2^30 needs at most 30 binary digits
        unordered_map<int, pair<int, int>> found;  // value -> its shortest substring, the earliest one when lengths tie
        int n = s.size();
        for (int start = 0; start < n; start++) {
            int value = 0;
            for (int end = start; end < min(n, start + longest); end++) {
                int digit = s[end] - '0';
                int doubled = value * 2;
                value = doubled + digit;
                int length = end - start + 1;
                auto kept = found.find(value);
                int keptLength = longest + 1;  // none yet: longer than any
                if (kept != found.end()) keptLength = kept->second.second - kept->second.first + 1;
                if (length < keptLength) found[value] = {start, end};
            }
        }
        vector<vector<int>> answers;
        for (auto& query : queries) {
            int first = query[0], second = query[1];
            int target = first ^ second;
            auto span = found.find(target);
            int left = -1, right = -1;
            if (span != found.end()) {
                left = span->second.first;
                right = span->second.second;
            }
            answers.push_back({left, right});
        }
        return answers;
    }
};

#include <algorithm>
#include <string>
#include <string_view>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> suggestedProducts(vector<string>& products, string searchWord) {
        vector<vector<string>> answer;
        for (size_t end = 1; end <= searchWord.size(); end++) {
            string prefix = searchWord.substr(0, end);
            vector<string_view> matches;  // views, so no name is copied
            for (const string& name : products) {
                if (name.compare(0, prefix.size(), prefix) == 0) matches.push_back(name);
            }
            sort(matches.begin(), matches.end());
            vector<string> found;
            for (size_t i = 0; i < matches.size() && i < 3; i++) {
                found.emplace_back(matches[i]);
            }
            answer.push_back(found);
        }
        return answer;
    }
};

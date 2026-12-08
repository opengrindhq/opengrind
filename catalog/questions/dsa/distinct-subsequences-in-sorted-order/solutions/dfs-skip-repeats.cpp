#include <algorithm>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> distinctSubsequencesSorted(string s) {
        vector<string> results;
        build(s, 0, string(), results);
        sort(results.begin(), results.end());
        return results;
    }

private:
    void build(const string& s, int start, string chosen, vector<string>& results) {
        results.push_back(chosen);
        set<char> tried;
        for (int i = start; i < (int)s.size(); i++) {
            if (tried.count(s[i])) continue;
            tried.insert(s[i]);
            build(s, i + 1, chosen + s[i], results);
        }
    }
};

#include <map>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> mostVisitedPattern(vector<string>& username, vector<string>& website, vector<int>& timestamp) {
        map<string, vector<string>> pagesByUser;
        for (size_t i = 0; i < username.size(); i++) pagesByUser[username[i]].push_back(website[i]);

        map<vector<string>, int> usersPerPattern;  // a map is ordered, so the first best pattern is the smallest
        for (auto& entry : pagesByUser) {
            const vector<string>& pages = entry.second;
            set<vector<string>> patterns;
            int m = pages.size();
            for (int a = 0; a < m; a++)
                for (int b = a + 1; b < m; b++)
                    for (int c = b + 1; c < m; c++)
                        patterns.insert({pages[a], pages[b], pages[c]});
            for (auto& p : patterns) usersPerPattern[p]++;
        }

        int best = 0;
        for (auto& e : usersPerPattern) best = max(best, e.second);
        for (auto& e : usersPerPattern)
            if (e.second == best) return e.first;
        return {};
    }
};

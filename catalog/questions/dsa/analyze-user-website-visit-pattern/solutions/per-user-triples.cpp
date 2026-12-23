#include <algorithm>
#include <map>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> mostVisitedPattern(vector<string>& username, vector<string>& website, vector<int>& timestamp) {
        // The timestamps are already in order, so each user's pages come out in time order.
        map<string, vector<string>> pagesByUser;
        for (size_t i = 0; i < username.size(); i++) pagesByUser[username[i]].push_back(website[i]);

        map<vector<string>, int> usersPerPattern;  // a map is ordered, so the first best pattern is the smallest
        for (auto& [name, pages] : pagesByUser) {
            // A set, so a user counts once for a pattern, however many ways they match it.
            set<vector<string>> patterns;
            int m = pages.size();
            for (int a = 0; a < m - 2; a++)
                for (int b = a + 1; b < m - 1; b++)
                    for (int c = b + 1; c < m; c++) {
                        vector<string> pick = {pages[a], pages[b], pages[c]};
                        patterns.insert(pick);
                    }
            for (auto& pattern : patterns) usersPerPattern[pattern]++;
        }

        int best = 0;
        for (auto& [pattern, count] : usersPerPattern) best = max(best, count);
        for (auto& [pattern, count] : usersPerPattern)
            if (count == best) return pattern;
        return {};
    }
};

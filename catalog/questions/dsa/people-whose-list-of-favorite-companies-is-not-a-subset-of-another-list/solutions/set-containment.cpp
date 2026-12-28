#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> peopleIndexes(vector<vector<string>>& favoriteCompanies) {
        int n = favoriteCompanies.size();
        vector<unordered_set<string>> sets(n);
        for (int i = 0; i < n; i++) {
            sets[i] = unordered_set<string>(favoriteCompanies[i].begin(), favoriteCompanies[i].end());
        }
        vector<int> result;
        for (int i = 0; i < n; i++) {
            const vector<string>& mine = favoriteCompanies[i];
            int holder = -1;  // someone whose list holds all of mine
            for (int j = 0; j < n; j++) {
                const unordered_set<string>& other = sets[j];
                // No two lists are the same, so only a longer list can hold all of mine.
                if (j == i || other.size() <= mine.size()) continue;
                size_t found = 0;
                for (const string& name : mine) {
                    if (!other.count(name)) break;  // one missing name is enough
                    found++;
                }
                if (found == mine.size()) {
                    holder = j;
                    break;
                }
            }
            if (holder == -1) result.push_back(i);
        }
        return result;
    }
};

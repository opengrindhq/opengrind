#include <algorithm>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> peopleIndexes(vector<vector<string>>& favoriteCompanies) {
        int n = favoriteCompanies.size();
        vector<set<string>> sets(n);
        for (int i = 0; i < n; i++) {
            sets[i] = set<string>(favoriteCompanies[i].begin(), favoriteCompanies[i].end());
        }
        vector<int> result;
        for (int i = 0; i < n; i++) {
            bool insideOther = false;
            for (int j = 0; j < n && !insideOther; j++) {
                // Lists are all different, so a list inside another one is always strictly smaller.
                if (j == i || sets[j].size() <= sets[i].size()) continue;
                if (includes(sets[j].begin(), sets[j].end(), sets[i].begin(), sets[i].end())) {
                    insideOther = true;
                }
            }
            if (!insideOther) result.push_back(i);
        }
        return result;
    }
};

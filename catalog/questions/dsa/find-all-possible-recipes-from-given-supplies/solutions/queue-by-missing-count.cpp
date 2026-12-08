#include <queue>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findAllRecipes(vector<string>& recipes, vector<vector<string>>& ingredients, vector<string>& supplies) {
        unordered_map<string, int> missing;
        unordered_map<string, vector<string>> neededBy;
        for (size_t i = 0; i < recipes.size(); i++) {
            missing[recipes[i]] = (int)ingredients[i].size();
            for (const string& item : ingredients[i]) neededBy[item].push_back(recipes[i]);
        }
        queue<string> ready;
        for (const string& item : supplies) ready.push(item);
        vector<string> made;
        while (!ready.empty()) {
            string item = ready.front();
            ready.pop();
            for (const string& dish : neededBy[item]) {
                if (--missing[dish] == 0) {
                    made.push_back(dish);
                    ready.push(dish);
                }
            }
        }
        return made;
    }
};

#include <algorithm>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findAllRecipes(vector<string>& recipes, vector<vector<string>>& ingredients, vector<string>& supplies) {
        unordered_map<string, const vector<string>*> needs;
        for (size_t i = 0; i < recipes.size(); i++) needs[recipes[i]] = &ingredients[i];
        unordered_set<string> have(supplies.begin(), supplies.end());
        vector<string> made;
        vector<string> todo = recipes;
        bool changed = true;
        while (changed) {
            vector<string> took;     // what this sweep makes
            vector<string> skipped;  // what this sweep checks and has to leave for the next one
            for (const string& dish : todo) {
                const vector<string>& items = *needs[dish];
                if (all_of(items.begin(), items.end(), [&](const string& item) { return have.count(item) > 0; })) {
                    have.insert(dish);
                    made.push_back(dish);
                    took.push_back(dish);
                } else {
                    skipped.push_back(dish);
                }
            }
            todo = skipped;
            changed = !took.empty();  // a sweep that makes nothing means no later sweep can either
        }
        return made;
    }
};

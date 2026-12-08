#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool withinSixDegrees(vector<vector<string>>& movies, string a, string b) {
        if (a == b) return true;
        unordered_map<string, vector<int>> moviesOf;
        for (int i = 0; i < (int)movies.size(); i++)
            for (auto& actor : movies[i]) moviesOf[actor].push_back(i);
        vector<bool> used(movies.size(), false);
        unordered_set<string> seen{a};
        vector<string> frontier{a};
        for (int round = 0; round < 6; round++) {
            vector<string> next;
            for (auto& actor : frontier) {
                auto it = moviesOf.find(actor);
                if (it == moviesOf.end()) continue;
                for (int i : it->second) {
                    if (used[i]) continue;
                    used[i] = true;
                    for (auto& other : movies[i]) {
                        if (other == b) return true;
                        if (seen.insert(other).second) next.push_back(other);
                    }
                }
            }
            frontier = next;
        }
        return false;
    }
};

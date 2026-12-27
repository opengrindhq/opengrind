#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool withinSixDegrees(vector<vector<string>>& movies, string a, string b) {
        if (a == b) return true;
        unordered_map<string, vector<int>> moviesOf;  // each actor's movies, by position
        for (int i = 0; i < (int)movies.size(); i++)
            for (auto& actor : movies[i]) moviesOf[actor].push_back(i);
        vector<bool> opened(movies.size(), false);
        unordered_map<string, int> stepsTo{{a, 0}};  // everyone reached so far, with their fewest steps from a
        vector<string> frontier{a};                  // the actors reached in the round before
        for (int steps = 1; steps <= 6; steps++) {
            vector<string> reached;
            for (auto& actor : frontier) {
                auto it = moviesOf.find(actor);
                if (it == moviesOf.end()) continue;
                for (int i : it->second) {
                    if (opened[i]) continue;
                    opened[i] = true;
                    for (auto& other : movies[i]) {
                        if (other == b) return true;
                        if (stepsTo.emplace(other, steps).second) reached.push_back(other);
                    }
                }
            }
            frontier = reached;
        }
        return false;
    }
};

#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestSufficientTeam(vector<string>& reqSkills, vector<vector<string>>& people) {
        for (int size = 1; ; size++) {
            vector<int> found = firstCover(reqSkills, people, 0, size, {}, {});
            if (!found.empty()) {
                return found;
            }
        }
    }

private:
    // Look for a group with `size` more people, taken from start onward, that leaves no skill missing.
    // An empty list means there is none.
    vector<int> firstCover(const vector<string>& reqSkills, const vector<vector<string>>& people, int start, int size,
                           const vector<int>& group, const unordered_set<string>& known) {
        if (size == 0) {
            vector<string> missing;
            for (const string& s : reqSkills) {
                if (!known.count(s)) {
                    missing.push_back(s);
                }
            }
            return missing.empty() ? group : vector<int>();
        }
        for (int i = start; i < (int)people.size(); i++) {
            vector<int> bigger = group;
            bigger.push_back(i);
            unordered_set<string> together = known;
            together.insert(people[i].begin(), people[i].end());
            vector<int> found = firstCover(reqSkills, people, i + 1, size - 1, bigger, together);
            if (!found.empty()) {
                return found;
            }
        }
        return {};
    }
};

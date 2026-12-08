#include <algorithm>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string rankTeams(vector<string>& votes) {
        string teams = votes[0];
        size_t size = teams.size();
        map<char, vector<int>> counts;
        for (char team : teams) {
            counts[team] = vector<int>(size, 0);
        }
        for (const string& vote : votes) {
            for (size_t position = 0; position < vote.size(); position++) {
                counts[vote[position]][position]++;
            }
        }
        sort(teams.begin(), teams.end(), [&](char a, char b) {
            const vector<int>& ca = counts[a];
            const vector<int>& cb = counts[b];
            for (size_t p = 0; p < size; p++) {
                if (ca[p] != cb[p]) {
                    return ca[p] > cb[p];
                }
            }
            return a < b;
        });
        return teams;
    }
};

#include <algorithm>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string rankTeams(vector<string>& votes) {
        string ranked = votes[0];
        size_t size = ranked.size();
        map<char, vector<int>> counts;
        for (char team : ranked) {
            counts[team] = vector<int>(size, 0);
        }
        for (const string& vote : votes) {
            for (size_t place = 0; place < size; place++) {
                counts[vote[place]][place]++;
            }
        }
        sort(ranked.begin(), ranked.end(), [&](char a, char b) {
            const vector<int>& countsA = counts[a];
            const vector<int>& countsB = counts[b];
            for (size_t place = 0; place < size; place++) {
                if (countsA[place] != countsB[place]) {
                    return countsA[place] > countsB[place];
                }
            }
            return a < b;  // the letter breaks a full tie
        });
        return ranked;
    }
};

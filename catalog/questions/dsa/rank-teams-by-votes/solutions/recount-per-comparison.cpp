#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string rankTeams(vector<string>& votes) {
        string ranked = votes[0];
        size_t size = ranked.size();

        auto tally = [&](char team) {
            vector<int> counts(size, 0);
            for (size_t place = 0; place < size; place++) {
                for (const string& vote : votes) {
                    if (vote[place] == team) counts[place]++;
                }
            }
            return counts;
        };

        sort(ranked.begin(), ranked.end(), [&](char a, char b) {
            vector<int> countsA = tally(a), countsB = tally(b);
            for (size_t place = 0; place < size; place++) {
                if (countsA[place] != countsB[place]) {
                    return countsA[place] > countsB[place];
                }
            }
            return a < b;  // every place ties, so the alphabet decides
        });
        return ranked;
    }
};

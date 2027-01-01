#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countLineups(int n, int k) {
        const long long MOD = 1000000007LL;
        vector<int> lineup;
        for (int stick = 1; stick <= n; stick++) lineup.push_back(stick);
        long long total = 0;
        do {
            int tallest = 0;
            vector<int> seenAt;  // the places of the sticks that are seen
            for (int place = 0; place < (int)lineup.size(); place++) {
                int stick = lineup[place];
                if (stick > tallest) {
                    tallest = stick;
                    seenAt.push_back(place);
                }
            }
            int seen = (int)seenAt.size();
            if (seen == k) total++;
        } while (next_permutation(lineup.begin(), lineup.end()));
        return (int)(total % MOD);
    }
};

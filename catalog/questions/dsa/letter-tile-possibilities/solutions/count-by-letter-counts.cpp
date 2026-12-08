#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numTilePossibilities(string tiles) {
        map<char, int> count;
        for (char c : tiles) count[c]++;
        vector<int> counts;
        for (auto& kv : count) counts.push_back(kv.second);

        // Each pick takes some tiles of every letter. Those tiles lay out in length! / (c1! c2! ...) rows.
        long long fact[8];
        fact[0] = 1;
        for (int i = 1; i <= 7; i++) fact[i] = fact[i - 1] * i;

        long long total = 0;
        vector<int> pick(counts.size(), 0);
        while (true) {
            int length = 0;
            for (int p : pick) length += p;
            if (length > 0) {
                long long arrangements = fact[length];
                for (int p : pick) arrangements /= fact[p];
                total += arrangements;
            }
            // Move to the next pick, like counting in a mixed-radix number.
            size_t k = 0;
            while (k < pick.size() && pick[k] == counts[k]) {
                pick[k] = 0;
                k++;
            }
            if (k == pick.size()) break;
            pick[k]++;
        }
        return (int)total;
    }
};

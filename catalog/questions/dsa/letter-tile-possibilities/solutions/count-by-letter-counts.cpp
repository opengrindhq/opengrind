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

        // Each choice takes some tiles of every letter. Those tiles lay out in length! / (c1! c2! ...) rows.
        long long fact[8];
        fact[0] = 1;
        for (int i = 1; i <= 7; i++) fact[i] = fact[i - 1] * i;

        long long total = 0;
        vector<int> choice(counts.size(), 0);
        while (true) {
            int length = 0;
            for (int c : choice) length += c;
            if (length > 0) {
                long long orders = fact[length];
                long long arrangements = orders;
                for (int c : choice) arrangements /= fact[c];  // c equal tiles swap in c! ways without changing the row
                total += arrangements;
            }
            // Move to the next choice, like counting in a mixed-radix number.
            size_t k = 0;
            while (k < choice.size() && choice[k] == counts[k]) {
                choice[k] = 0;
                k++;
            }
            if (k == choice.size()) break;
            choice[k]++;
        }
        return (int)total;
    }
};

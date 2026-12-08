#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int countRearrangeable(string text) {
        unordered_map<int, long long> counts;
        counts[0] = 1;
        int mask = 0;
        long long total = 0;
        for (char ch : text) {
            mask ^= 1 << (ch - 'a');
            total += counts[mask];
            for (int bit = 0; bit < 26; bit++) {
                auto it = counts.find(mask ^ (1 << bit));
                if (it != counts.end()) total += it->second;
            }
            counts[mask]++;
        }
        return (int)total;
    }
};

#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfWays(string corridor) {
        const long long MOD = 1000000007LL;
        int n = corridor.size();
        long long count = 0;
        // Try every set of dividers: mask[i-1] means a divider between positions i-1 and i.
        // mask counts up in binary, lowest bit first; its last slot turns true when every set is tried.
        vector<bool> mask(n, false);
        while (!mask[n - 1]) {
            vector<string> sections(1);
            for (int i = 0; i < n; i++) {
                if (i > 0 && mask[i - 1]) sections.push_back("");
                sections.back() += corridor[i];
            }
            vector<int> seats;
            for (const string& section : sections) seats.push_back(std::count(section.begin(), section.end(), 'S'));
            if (all_of(seats.begin(), seats.end(), [](int held) { return held == 2; })) count++;
            int bit = 0;
            while (mask[bit]) mask[bit++] = false;
            mask[bit] = true;
        }
        return (int)(count % MOD);
    }
};

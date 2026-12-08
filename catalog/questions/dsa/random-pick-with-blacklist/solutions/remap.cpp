#include <random>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
    int size;
    unordered_map<int, int> remap;
    mt19937 gen;

public:
    Solution(int n, vector<int>& blacklist, int blacklistSize)
        : size(n - blacklistSize), gen(random_device{}()) {
        unordered_set<int> blocked(blacklist.begin(), blacklist.end());
        // The next free value at or above the new range.
        int candidate = size;
        for (int b : blacklist) {
            if (b < size) {
                while (blocked.count(candidate)) candidate++;
                remap[b] = candidate++;
            }
        }
    }

    int pick() {
        uniform_int_distribution<int> dist(0, size - 1);
        int r = dist(gen);
        auto it = remap.find(r);
        return it == remap.end() ? r : it->second;
    }
};

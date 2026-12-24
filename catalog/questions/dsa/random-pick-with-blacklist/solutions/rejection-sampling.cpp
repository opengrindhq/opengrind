#include <random>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
    int n;
    unordered_set<int> blocked;
    mt19937 gen;

public:
    Solution(int n, vector<int>& blacklist, int blacklistSize)
        : n(n), blocked(blacklist.begin(), blacklist.end()), gen(random_device{}()) {}

    int pick() {
        uniform_int_distribution<int> dist(0, n - 1);
        // Draw until the value is not blacklisted.
        while (true) {
            int value = dist(gen);
            if (!blocked.count(value)) return value;
        }
    }
};

#include <random>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    Solution(int m, int n) : cols(n), total((long long)m * n), free((long long)m * n), rng(random_device{}()) {}

    vector<int> flip() {
        uniform_int_distribution<long long> pick(0, free - 1);
        long long slot = pick(rng);
        long long cell = lookup(slot);
        free--;
        // The last slot drops out of the range, so its cell moves into the drawn slot.
        long long lastSlot = free;
        long long lastCell = lookup(lastSlot);
        moved[slot] = lastCell;
        return {(int)(cell / cols), (int)(cell % cols)};
    }

    void reset() {
        free = total;
        moved.clear();
    }

private:
    long long lookup(long long slot) {
        auto it = moved.find(slot);
        return it == moved.end() ? slot : it->second;
    }

    int cols;
    long long total;
    long long free;
    // slot -> the cell moved into it. A slot not in here stands for the cell with its own number.
    unordered_map<long long, long long> moved;
    mt19937 rng;
};

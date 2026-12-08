#include <random>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    Solution(int m, int n) : cols(n), total((long long)m * n), freeCount((long long)m * n), rng(random_device{}()) {}

    vector<int> flip() {
        uniform_int_distribution<long long> pick(0, freeCount - 1);
        long long r = pick(rng);
        long long idx = lookup(r);
        freeCount--;
        moved[r] = lookup(freeCount);
        return {(int)(idx / cols), (int)(idx % cols)};
    }

    void reset() {
        freeCount = total;
        moved.clear();
    }

private:
    long long lookup(long long i) {
        auto it = moved.find(i);
        return it == moved.end() ? i : it->second;
    }

    int cols;
    long long total;
    long long freeCount;
    unordered_map<long long, long long> moved;
    mt19937 rng;
};

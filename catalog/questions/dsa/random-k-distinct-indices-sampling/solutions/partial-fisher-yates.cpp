#include <numeric>
#include <random>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sampleIndices(int low, int high) {
        static mt19937 gen(random_device{}());
        uniform_int_distribution<int> pickK(low, high);
        int k = pickK(gen);
        vector<int> pool(12);
        iota(pool.begin(), pool.end(), 0);
        for (int i = 0; i < k; i++) {
            uniform_int_distribution<int> pick(i, 11);
            swap(pool[i], pool[pick(gen)]);
        }
        pool.resize(k);
        return pool;
    }
};

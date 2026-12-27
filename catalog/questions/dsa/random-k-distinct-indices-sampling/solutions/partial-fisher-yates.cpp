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
            int unused = 12 - i;  // spots i to 11 hold the indices not used yet
            uniform_int_distribution<int> pick(0, unused - 1);
            int j = i + pick(gen);
            swap(pool[i], pool[j]);
        }
        pool.resize(k);
        return pool;
    }
};

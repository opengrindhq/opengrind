#include <random>
#include <vector>
using namespace std;

class Solution {
public:
    Solution(vector<int>& nums) : original(nums), rng(random_device{}()) {}

    vector<int> reset() {
        return original;
    }

    vector<int> shuffle() {
        vector<int> pool = original;
        vector<int> result;
        while (!pool.empty()) {
            int pick = uniform_int_distribution<int>(0, (int)pool.size() - 1)(rng);
            int value = pool[pick];
            pool.erase(pool.begin() + pick);
            result.push_back(value);
        }
        return result;
    }

private:
    vector<int> original;
    mt19937 rng;
};

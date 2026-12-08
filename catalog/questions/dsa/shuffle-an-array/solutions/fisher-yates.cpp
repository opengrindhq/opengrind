#include <random>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    Solution(vector<int>& nums) : original(nums), current(nums), rng(random_device{}()) {}

    vector<int> reset() {
        current = original;
        return current;
    }

    vector<int> shuffle() {
        for (int i = (int)current.size() - 1; i > 0; i--) {
            uniform_int_distribution<int> pick(0, i);
            swap(current[i], current[pick(rng)]);
        }
        return current;
    }

private:
    vector<int> original;
    vector<int> current;
    mt19937 rng;
};

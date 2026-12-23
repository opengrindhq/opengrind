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
            int free = i + 1;  // positions 0 to i hold the values not placed yet
            int j = uniform_int_distribution<int>(0, free - 1)(rng);
            swap(current[i], current[j]);
        }
        return current;
    }

private:
    vector<int> original;
    vector<int> current;
    mt19937 rng;
};

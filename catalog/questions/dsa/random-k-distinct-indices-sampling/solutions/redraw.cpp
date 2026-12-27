#include <random>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sampleIndices(int low, int high) {
        static mt19937 gen(random_device{}());
        uniform_int_distribution<int> pickK(low, high);
        uniform_int_distribution<int> pickIndex(0, 11);
        int k = pickK(gen);
        vector<bool> taken(12, false);
        vector<int> picked;
        while ((int)picked.size() < k) {
            int index = pickIndex(gen);
            if (!taken[index]) {
                taken[index] = true;
                picked.push_back(index);
            }
        }
        return picked;
    }
};

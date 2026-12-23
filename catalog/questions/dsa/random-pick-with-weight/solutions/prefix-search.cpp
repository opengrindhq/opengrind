#include <random>
#include <vector>
using namespace std;

class Solution {
public:
    Solution(vector<int>& w) : gen(random_device{}()) {
        long long total = 0;
        for (int x : w) {
            total += x;
            prefix.push_back(total);
        }
        dist = uniform_int_distribution<long long>(1, total);
    }

    int pickIndex() {
        // Every index owns as many numbers from 1 to the total as its weight, so a random number lands in its stretch.
        long long r = dist(gen);
        int low = 0, high = (int)prefix.size() - 1;
        while (low < high) {
            int mid = (low + high) / 2;
            if (prefix[mid] >= r) {
                high = mid;
            } else {
                low = mid + 1;
            }
        }
        return low;
    }

private:
    vector<long long> prefix;
    mt19937 gen;
    uniform_int_distribution<long long> dist;
};

#include <algorithm>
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
        long long r = dist(gen);
        return (int)(lower_bound(prefix.begin(), prefix.end(), r) - prefix.begin());
    }

private:
    vector<long long> prefix;
    mt19937 gen;
    uniform_int_distribution<long long> dist;
};

#include <vector>
using namespace std;

class Solution {
public:
    long long countGroups(vector<int>& nums) {
        long long c[3] = {0, 0, 0};
        for (int value : nums) c[value % 3]++;
        long long c0 = c[0], c1 = c[1], c2 = c[2];
        long long pairs = c0 * (c0 - 1) / 2 + c1 * c2;
        long long triples = c0 * (c0 - 1) * (c0 - 2) / 6 + c1 * (c1 - 1) * (c1 - 2) / 6 + c2 * (c2 - 1) * (c2 - 2) / 6 + c0 * c1 * c2;
        return pairs + triples;
    }
};

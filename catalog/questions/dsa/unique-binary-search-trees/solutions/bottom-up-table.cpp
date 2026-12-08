#include <vector>
using namespace std;

class Solution {
public:
    int numTrees(int n) {
        vector<long long> ways(n + 1, 0);
        ways[0] = 1;
        for (int size = 1; size <= n; size++) {
            for (int left = 0; left < size; left++) {
                ways[size] += ways[left] * ways[size - 1 - left];
            }
        }
        return (int)ways[n];
    }
};

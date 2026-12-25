#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int numFactoredBinaryTrees(vector<int>& arr) {
        const long long MOD = 1000000007LL;
        vector<int> values = arr;
        sort(values.begin(), values.end());
        unordered_map<int, long long> ways;
        long long answer = 0;
        for (int x : values) {
            long long total = 1;  // the tree that is just x
            for (int a : values) {
                for (int b : values) {
                    if ((long long)a * b == x && ways.count(a) && ways.count(b)) {
                        total = (total + ways[a] * ways[b]) % MOD;
                    }
                }
            }
            ways[x] = total;
            answer = (answer + total) % MOD;
        }
        return (int)answer;
    }
};

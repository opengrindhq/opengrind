#include <unordered_map>
#include <vector>
using namespace std;

const long long MOD = 1000000007LL;

class Solution {
public:
    vector<int> waysToFillArray(vector<vector<int>>& queries) {
        vector<int> answers;
        for (auto& query : queries) {
            int n = query[0], k = query[1];
            vector<int> divisors;
            unordered_map<int, long long> counts;
            for (int d = 1; d <= k; d++) {
                if (k % d == 0) {
                    divisors.push_back(d);
                    counts[d] = 1;  // one slot: it must hold the product itself
                }
            }
            for (int slots = 2; slots <= n; slots++) {
                unordered_map<int, long long> newCounts;
                for (int product : divisors) {
                    long long total = 0;
                    for (int last : divisors) {
                        // The newest slot holds last, so the other slots multiply to left.
                        if (product % last == 0) {
                            int left = product / last;
                            total += counts[left];
                        }
                    }
                    newCounts[product] = total % MOD;
                }
                counts = newCounts;
            }
            answers.push_back((int)counts[k]);
        }
        return answers;
    }
};

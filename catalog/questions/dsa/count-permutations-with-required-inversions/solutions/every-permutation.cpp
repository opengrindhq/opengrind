#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfPermutations(int n, vector<vector<int>>& requirements) {
        const int MOD = 1000000007;
        vector<int> perm(n);
        iota(perm.begin(), perm.end(), 0);
        int count = 0;
        do {
            // soFar[i] is how many inversions the values up to position i have.
            vector<int> soFar;
            int inversions = 0;
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < i; j++) {
                    if (perm[j] > perm[i]) inversions++;
                }
                soFar.push_back(inversions);
            }
            bool fits = true;
            for (auto& r : requirements) {
                if (soFar[r[0]] != r[1]) fits = false;
            }
            if (fits) count = (count + 1) % MOD;
        } while (next_permutation(perm.begin(), perm.end()));
        return count;
    }
};

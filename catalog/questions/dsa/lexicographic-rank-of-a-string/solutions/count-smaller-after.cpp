#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int lexicographicRank(string s) {
        int n = s.size();
        vector<long long> fact(n + 1, 1);  // fact[k]: how many ways k letters can be ordered
        for (int k = 1; k <= n; k++) {
            long long fewer = fact[k - 1];
            fact[k] = k * fewer;  // any of the k letters first, then the others in any order
        }
        long long before = 0;
        for (int i = 0; i < n; i++) {
            char letter = s[i];
            int smaller = 0;
            for (int j = i + 1; j < n; j++) {
                if (s[j] < letter) smaller++;
            }
            long long orders = fact[n - 1 - i];
            long long added = smaller * orders;  // each smaller letter here, then the rest in any order
            before += added;
        }
        return (int)(before + 1);
    }
};

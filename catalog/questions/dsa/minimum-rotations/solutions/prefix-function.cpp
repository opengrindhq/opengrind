#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minRotations(string s) {
        int n = s.size();
        vector<int> pi(n, 0);
        for (int i = 1; i < n; i++) {
            int k = pi[i - 1];
            while (k > 0 && s[i] != s[k]) k = pi[k - 1];
            if (s[i] == s[k]) k++;
            pi[i] = k;
        }
        int p = n - pi[n - 1];
        return n % p == 0 ? p : n;
    }
};

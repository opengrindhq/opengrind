#include <string>
using namespace std;

class Solution {
public:
    int countOriginal(string s) {
        const long long MOD = 1000000007LL;
        long long ans = 1;
        int n = s.size();
        int i = 0;
        while (i < n) {
            int j = i;
            while (j < n && s[j] == s[i]) j++;
            int size = j - i;  // letters in this block, and the choices it gives
            ans = ans * size % MOD;
            i = j;
        }
        return (int)ans;
    }
};

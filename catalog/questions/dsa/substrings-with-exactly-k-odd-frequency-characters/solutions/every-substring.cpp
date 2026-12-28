#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long countOddSubstrings(string s, int k) {
        int n = s.size();
        long long ans = 0;
        for (int start = 0; start < n; start++) {
            vector<int> counts(5, 0);  // how many times each letter appears in the substring
            int odd = 0;               // how many of those counts are odd
            for (int end = start; end < n; end++) {
                int letter = s[end] - 'a';
                counts[letter]++;
                odd += counts[letter] % 2 == 1 ? 1 : -1;
                if (odd == k) ans++;
            }
        }
        return ans;
    }
};

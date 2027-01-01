#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countKSubsequencesWithMaxBeauty(string s, int k) {
        const long long MOD = 1000000007LL;
        vector<int> counted(26, 0);
        for (char ch : s) counted[ch - 'a']++;
        vector<int> freq;
        for (int f : counted) {
            if (f > 0) freq.push_back(f);
        }
        int distinct = freq.size();
        if (distinct < k) return 0;
        long long best = 0;
        long long total = 0;
        // Every way to pick k different letters, starting with the first k.
        vector<int> picked(k);
        for (int i = 0; i < k; i++) picked[i] = i;
        while (true) {
            long long beauty = 0;
            long long ways = 1;
            for (int letter : picked) {
                int size = freq[letter];
                beauty += size;
                ways = ways * size % MOD;  // this letter can sit at any of its positions
            }
            if (beauty > best) {
                best = beauty;
                total = ways;
            } else if (beauty == best) {
                total = (total + ways) % MOD;
            }
            // The next set: move the last letter that still can move, and restart the ones after it.
            int j = k - 1;
            while (j >= 0 && picked[j] == distinct - k + j) j--;
            if (j < 0) break;
            picked[j]++;
            for (int m = j + 1; m < k; m++) picked[m] = picked[m - 1] + 1;
        }
        return (int)total;
    }
};

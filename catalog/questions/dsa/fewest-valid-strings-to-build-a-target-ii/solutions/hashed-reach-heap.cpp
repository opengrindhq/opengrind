#include <queue>
#include <string>
#include <unordered_set>
#include <utility>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minValidStrings(vector<string>& words, string target) {
        const long long P1 = 1000000007LL, P2 = 998244353LL, B1 = 131, B2 = 137;
        int n = target.size();
        // Hashes of every prefix of the target, under two moduli, and the powers of the base.
        vector<long long> h1(n + 1, 0), h2(n + 1, 0), pw1(n + 1, 1), pw2(n + 1, 1);
        for (int i = 0; i < n; i++) {
            long long code = (unsigned char)target[i];
            h1[i + 1] = (h1[i] * B1 + code) % P1;
            h2[i + 1] = (h2[i] * B2 + code) % P2;
            pw1[i + 1] = pw1[i] * B1 % P1;
            pw2[i + 1] = pw2[i] * B2 % P2;
        }
        // The hash of every prefix of every word, joined into one number per prefix.
        unordered_set<long long> known;
        int longest = 0;
        for (const string& word : words) {
            longest = max(longest, (int)word.size());
            long long a = 0, b = 0;
            for (unsigned char ch : word) {
                a = (a * B1 + ch) % P1;
                b = (b * B2 + ch) % P2;
                known.insert(a * P2 + b);
            }
        }
        // reach[i]: the longest valid piece that starts at position i. Shorter pieces from i are valid too.
        vector<int> reach(n, 0);
        for (int i = 0; i < n; i++) {
            int lo = 0, hi = min(longest, n - i);
            while (lo < hi) {
                int mid = (lo + hi + 1) / 2;
                int stop = i + mid;  // where a piece of mid letters ends
                long long a = ((h1[stop] - h1[i] * pw1[mid]) % P1 + P1) % P1;
                long long b = ((h2[stop] - h2[i] * pw2[mid]) % P2 + P2) % P2;
                if (known.count(a * P2 + b)) {
                    lo = mid;
                } else {
                    hi = mid - 1;
                }
            }
            reach[i] = lo;
        }
        // best[j]: fewest pieces that spell target[:j], or -1.
        vector<int> best(n + 1, -1);
        best[0] = 0;
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> heap;
        for (int j = 1; j <= n; j++) {
            int i = j - 1;
            int end = i + reach[i];
            if (best[i] >= 0 && reach[i] > 0) heap.push({best[i], end});
            while (!heap.empty() && heap.top().second < j) heap.pop();
            if (!heap.empty()) best[j] = heap.top().first + 1;
        }
        return best[n];
    }
};

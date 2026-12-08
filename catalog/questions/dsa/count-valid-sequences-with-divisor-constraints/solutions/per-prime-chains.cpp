#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countNiceSequences(vector<int>& arr) {
        const long long MOD = 1000000007LL;
        int n = arr.size();
        vector<bool> isComposite(n + 1, false);
        vector<int> primes;
        for (int i = 2; i <= n; i++) {
            if (isComposite[i]) continue;
            primes.push_back(i);
            for (int j = i * i; j <= n; j += i) isComposite[j] = true;
        }
        map<pair<int, int>, int> required;
        for (int m = 1; m <= n; m++) {
            int x = arr[m - 1];
            if (x == -1) continue;
            if (x < 0 || x >= m) return 0;
            for (int p : primes) {
                if (p > m) break;
                long long pj = p;
                for (int j = 1; m % pj == 0; j++) {
                    int r = (int)(x % pj);
                    auto key = make_pair(p, j);
                    auto it = required.find(key);
                    if (it != required.end() && it->second != r) return 0;
                    required[key] = r;
                    pj *= p;
                }
            }
        }
        long long result = 1;
        for (int p : primes) {
            vector<long long> chain(1, 1);
            long long prev = 1;
            long long pj = p;
            for (int j = 1; pj <= n; j++) {
                auto it = required.find(make_pair(p, j));
                vector<long long> cur(pj, 0);
                for (long long w = 0; w < pj; w++) {
                    if (it == required.end() || w == it->second) cur[w] = chain[w % prev];
                }
                chain = cur;
                prev = pj;
                pj *= p;
            }
            long long total = 0;
            for (long long v : chain) total += v;
            result = result * (total % MOD) % MOD;
        }
        return (int)result;
    }
};

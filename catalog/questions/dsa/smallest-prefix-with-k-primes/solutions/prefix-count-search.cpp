#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestPrefixWithKPrimes(vector<vector<int>>& queries) {
        int limit = 1;
        for (auto& q : queries) limit = max(limit, q[1]);
        vector<char> isPrime(limit + 1, 1);
        isPrime[0] = isPrime[1] = 0;
        for (int i = 2; (long long)i * i <= limit; i++) {
            if (isPrime[i]) {
                int square = i * i;  // smaller multiples of i are already struck out
                for (int j = square; j <= limit; j += i) isPrime[j] = 0;
            }
        }
        vector<int> count(limit + 1, 0);  // count[x] = primes from 1 to x
        for (int x = 1; x <= limit; x++) count[x] = count[x - 1] + (isPrime[x] ? 1 : 0);
        vector<int> answers;
        answers.reserve(queries.size());
        for (auto& q : queries) {
            int a = q[0], b = q[1], k = q[2];
            int before = count[a - 1];  // primes too small for this query
            int target = before + k;
            int reach = count[b];
            if (reach < target) {
                answers.push_back(-1);
                continue;
            }
            int lo = 0, hi = (int)count.size();
            while (lo < hi) {  // find the first x with count[x] >= target
                int mid = lo + (hi - lo) / 2;
                int midCount = count[mid];
                if (midCount < target) lo = mid + 1;
                else hi = mid;
            }
            answers.push_back(lo);
        }
        return answers;
    }
};

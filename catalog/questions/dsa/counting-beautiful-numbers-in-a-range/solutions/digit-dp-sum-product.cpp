#include <map>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int beautifulNumbers(int l, int r) {
        long long upToR = countUpto(r);
        long long belowL = countUpto(l - 1);
        return (int)(upToR - belowL);
    }

private:
    struct Start {
        int s;
        long long p, n;
        int top;
    };

    long long countUpto(long long x) {
        string digits = to_string(x);
        // How many starts are already below x, for each (digit sum, digit product). Sum 0 means no nonzero digit yet.
        map<pair<int, long long>, long long> below;
        int ownSum = 0;  // the digits of x itself so far
        long long ownProduct = 1;
        for (char ch : digits) {
            int bound = ch - '0';
            // A start below x can take any next digit. The digits of x itself drop below x only with a smaller one.
            vector<Start> starts;
            for (auto& entry : below) {
                starts.push_back({entry.first.first, entry.first.second, entry.second, 10});
            }
            starts.push_back({ownSum, ownProduct, 1, bound});
            below.clear();
            for (auto& [s, p, n, top] : starts) {
                for (int d = 0; d < top; d++) {
                    pair<int, long long> key = (s || d) ? make_pair(s + d, p * d) : make_pair(0, 1LL);
                    below[key] += n;
                }
            }
            if (ownSum || bound) {
                ownSum += bound;
                ownProduct *= bound;
            }
        }
        long long total = (ownSum > 0 && ownProduct % ownSum == 0) ? 1 : 0;
        for (auto& entry : below) {
            int s = entry.first.first;
            long long p = entry.first.second;
            if (s > 0 && p % s == 0) total += entry.second;
        }
        return total;
    }
};

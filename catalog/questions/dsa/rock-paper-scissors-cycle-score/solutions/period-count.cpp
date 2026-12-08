#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> cycleScore(long long k, string first, string second) {
        long long a = first.size(), b = second.size();
        long long period = a / gcd(a, b) * b;
        auto tally = [&](long long count, long long& firstWins, long long& secondWins) {
            firstWins = secondWins = 0;
            for (long long game = 0; game < count; game++) {
                char x = first[game % a];
                char y = second[game % b];
                if (x == y) continue;
                bool firstBeats = (x == 'R' && y == 'S') || (x == 'S' && y == 'P') || (x == 'P' && y == 'R');
                if (firstBeats) firstWins++; else secondWins++;
            }
        };
        long long cycleFirst, cycleSecond, leftFirst, leftSecond;
        tally(period, cycleFirst, cycleSecond);
        tally(k % period, leftFirst, leftSecond);
        long long full = k / period;
        return {full * cycleFirst + leftFirst, full * cycleSecond + leftSecond};
    }
};

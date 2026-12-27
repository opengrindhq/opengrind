#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int peopleAwareOfSecret(int n, int delay, int forget) {
        const long long MOD = 1000000007LL;
        // learned[day]: new people that day. prefix[day]: people who have heard it on any day up to this one.
        vector<long long> learned(n + 1, 0), prefix(n + 1, 0);
        learned[1] = 1;
        prefix[1] = 1;
        for (int day = 2; day <= n; day++) {
            if (day - delay >= 1) {
                // Those who heard it at least `delay` days ago, less those who have forgotten it by today.
                long long ready = prefix[day - delay];
                long long forgotten = prefix[max(0, day - forget)];
                learned[day] = (ready - forgotten + MOD) % MOD;
            }
            prefix[day] = (prefix[day - 1] + learned[day]) % MOD;
        }
        long long forgotten = prefix[max(0, n - forget)];
        long long known = (prefix[n] - forgotten + MOD) % MOD;
        return (int)known;
    }
};

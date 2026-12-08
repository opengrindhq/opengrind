#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minSkips(vector<int>& dist, int speed, int hoursBefore) {
        int n = dist.size();
        // The clock is kept in units of 1/speed hour, so every reading is a whole number.
        const long long UNREACHABLE = LLONG_MAX / 4;
        long long limit = (long long)hoursBefore * speed;
        vector<long long> best(n + 1, UNREACHABLE);
        best[0] = 0;
        for (int i = 0; i < n; i++) {
            bool isLast = (i == n - 1);
            vector<long long> upcoming(n + 1, UNREACHABLE);
            for (int j = 0; j <= i; j++) {
                if (best[j] == UNREACHABLE) continue;
                long long arrive = best[j] + dist[i];
                long long rested = isLast ? arrive : (arrive + speed - 1) / speed * speed;
                upcoming[j] = min(upcoming[j], rested);
                upcoming[j + 1] = min(upcoming[j + 1], arrive);
            }
            best = upcoming;
        }
        for (int j = 0; j <= n; j++) {
            if (best[j] <= limit) return j;
        }
        return -1;
    }
};

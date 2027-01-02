#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSkips(vector<int>& dist, int speed, int hoursBefore) {
        // The clock is kept in units of 1/speed hour, so every reading is a whole number.
        long long limit = (long long)hoursBefore * speed;
        int result = fewest(dist, speed, limit, 0, 0);
        return result >= UNREACHABLE ? -1 : result;
    }

private:
    static constexpr int UNREACHABLE = 1000000000;

    // Fewest rests to skip from road i onwards, when the clock shows `clock` as road i starts.
    int fewest(const vector<int>& dist, int speed, long long limit, int i, long long clock) {
        long long arrive = clock + dist[i];
        if (i == (int)dist.size() - 1) {
            return arrive <= limit ? 0 : UNREACHABLE;
        }
        int best = UNREACHABLE;
        for (int skip = 0; skip < 2; skip++) {
            // Rest until the next whole hour, or skip the rest and leave straight away.
            long long leave = skip == 1 ? arrive : (arrive + speed - 1) / speed * speed;
            best = min(best, skip + fewest(dist, speed, limit, i + 1, leave));
        }
        return best;
    }
};

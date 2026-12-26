#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minDayToBuyAll(vector<int>& counts, vector<int>& offerDays, vector<int>& offerTypes) {
        long long total = 0;
        for (int k : counts) total += k;
        auto enough = [&](long long day) -> bool {
            long long need = 2 * total - day;
            if (need <= 0) return true;
            vector<long long> best(counts.size(), 0);
            for (size_t j = 0; j < offerDays.size(); j++) {
                int c = offerTypes[j];
                if (offerDays[j] <= day && offerDays[j] > best[c]) best[c] = offerDays[j];
            }
            vector<pair<long long, long long>> events;
            for (size_t c = 0; c < counts.size(); c++)
                if (best[c] > 0) events.push_back(make_pair(best[c], (long long)counts[c]));
            sort(events.rbegin(), events.rend());
            long long cur = day, pool = 0, sale = 0;
            for (size_t i = 0; i < events.size(); i++) {
                long long d = events[i].first, amount = events[i].second;
                long long k = min(pool, cur - d);
                sale += k;
                pool -= k;
                pool += amount;
                cur = d;
            }
            sale += min(pool, cur);
            return sale >= need;
        };
        for (long long day = 1; day <= 2 * total; day++) {
            if (enough(day)) return (int)day;
        }
        return (int)(2 * total);
    }
};

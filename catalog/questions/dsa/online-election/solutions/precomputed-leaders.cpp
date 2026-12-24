#include <unordered_map>
#include <vector>
using namespace std;

class TopVotedCandidate {
    vector<int> times;
    vector<int> leaders;

public:
    TopVotedCandidate(vector<int>& persons, vector<int>& times) : times(times) {
        unordered_map<int, int> counts;
        int lead = -1, leadCount = 0;
        for (size_t i = 0; i < persons.size(); i++) {
            int p = persons[i];
            int count = ++counts[p];
            // A tie goes to this candidate, because this vote is the newest one.
            if (count >= leadCount) {
                lead = p;
                leadCount = count;
            }
            leaders.push_back(lead);
        }
    }

    int q(int t) {
        // The last vote cast at or before t decides the leader at time t. It is always between lo and hi.
        int lo = 0, hi = int(times.size()) - 1;
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            if (times[mid] <= t) lo = mid;
            else hi = mid - 1;
        }
        return leaders[lo];
    }
};

#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class TopVotedCandidate {
    vector<int> times;
    vector<int> leaders;

public:
    TopVotedCandidate(vector<int>& persons, vector<int>& times) : times(times), leaders(persons.size()) {
        unordered_map<int, int> counts;
        int lead = -1, leadCount = 0;
        for (size_t i = 0; i < persons.size(); i++) {
            int count = ++counts[persons[i]];
            // A tie goes to this candidate, because this vote is the newest one.
            if (count >= leadCount) {
                lead = persons[i];
                leadCount = count;
            }
            leaders[i] = lead;
        }
    }

    int q(int t) {
        // The last vote cast at or before t decides the leader at time t.
        int idx = int(upper_bound(times.begin(), times.end(), t) - times.begin()) - 1;
        return leaders[idx];
    }
};

#include <unordered_map>
#include <vector>
using namespace std;

class TopVotedCandidate {
    vector<int> persons;
    vector<int> times;

public:
    TopVotedCandidate(vector<int>& persons, vector<int>& times) : persons(persons), times(times) {}

    int q(int t) {
        // Replay the votes cast by time t, from the first one, for every query.
        unordered_map<int, int> counts;
        int lead = -1, leadCount = 0;
        size_t i = 0;
        while (i < times.size() && times[i] <= t) {
            int p = persons[i];
            int count = ++counts[p];
            // A tie goes to this candidate, because this vote is the newest one.
            if (count >= leadCount) {
                lead = p;
                leadCount = count;
            }
            i++;
        }
        return lead;
    }
};

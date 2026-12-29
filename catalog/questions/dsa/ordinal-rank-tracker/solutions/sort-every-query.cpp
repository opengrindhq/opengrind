#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class SORTracker {
    vector<pair<string, int>> places;  // in the order they were added
    int asked = 0;                     // how many get calls so far

public:
    SORTracker() {}

    void add(string name, int score) {
        places.push_back({name, score});
    }

    string get() {
        asked++;
        // Higher score first; on a tie, the smaller name first.
        vector<pair<string, int>> ranking = places;
        sort(ranking.begin(), ranking.end(), [](const pair<string, int>& a, const pair<string, int>& b) {
            if (a.second != b.second) return a.second > b.second;
            return a.first < b.first;
        });
        return ranking[asked - 1].first;
    }
};

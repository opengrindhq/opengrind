#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class RecommendationIndex {
public:
    RecommendationIndex(vector<int>& ratings) : ratings(ratings), links(ratings.size()) {}

    bool addSimilarity(int a, int b) {
        unordered_set<int> group = groupOf(a);
        links[a].push_back(b);
        links[b].push_back(a);
        return !group.count(b);
    }

    vector<int> recommend(int movie, int k) {
        unordered_set<int> group = groupOf(movie);
        vector<int> others;
        for (int m : group) {
            if (m != movie) others.push_back(m);
        }
        sort(others.begin(), others.end(), [&](int x, int y) {
            return ratings[x] != ratings[y] ? ratings[x] > ratings[y] : x < y;
        });
        if ((int)others.size() > k) others.resize(k);
        return others;
    }

private:
    vector<int> ratings;
    vector<vector<int>> links;

    unordered_set<int> groupOf(int start) {
        unordered_set<int> seen = {start};
        vector<int> frontier = {start};
        while (!frontier.empty()) {
            // One link further out, leaving out the movies already seen.
            vector<int> next;
            for (int x : frontier) {
                for (int y : links[x]) {
                    if (seen.insert(y).second) next.push_back(y);
                }
            }
            frontier = next;
        }
        return seen;
    }
};

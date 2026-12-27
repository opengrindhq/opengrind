#include <queue>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class TopMovies {
    int k;
    // movie -> its number of ratings now, always up to date
    unordered_map<string, int> counts;
    // One (negated count, movie) entry for every rating. The smallest pair is in front:
    // highest count first, then the smaller name. Some entries are out of date.
    priority_queue<pair<int, string>, vector<pair<int, string>>, greater<pair<int, string>>> heap;

public:
    TopMovies(int k) : k(k) {}

    void rate(string movie) {
        int count = ++counts[movie];
        heap.push({-count, movie});
    }

    vector<string> top() {
        vector<pair<int, string>> kept;
        while (!heap.empty() && (int)kept.size() < k) {
            pair<int, string> entry = heap.top();
            int stored = -entry.first;
            int now = counts[entry.second];
            heap.pop();
            // An entry is up to date only if it holds the movie's count now.
            if (stored == now) kept.push_back(entry);
        }
        // The kept entries are still good, so they go back for the next call.
        for (auto& entry : kept) heap.push(entry);
        vector<string> names;
        for (auto& entry : kept) names.push_back(entry.second);
        return names;
    }
};

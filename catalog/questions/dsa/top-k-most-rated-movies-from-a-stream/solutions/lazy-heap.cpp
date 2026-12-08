#include <queue>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class TopMovies {
    int k;
    unordered_map<string, int> counts;
    // Smallest (negated count, name) first, so the best current entry is on top.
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
            heap.pop();
            if (counts[entry.second] == -entry.first) kept.push_back(entry);
        }
        for (auto& entry : kept) heap.push(entry);
        vector<string> names;
        for (auto& entry : kept) names.push_back(entry.second);
        return names;
    }
};

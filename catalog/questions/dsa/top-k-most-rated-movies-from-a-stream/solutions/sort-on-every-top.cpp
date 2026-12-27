#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class TopMovies {
    int k;
    unordered_map<string, int> counts;  // movie -> its number of ratings

public:
    TopMovies(int k) : k(k) {}

    void rate(string movie) {
        counts[movie]++;
    }

    vector<string> top() {
        vector<string> ranked;
        for (auto& [movie, count] : counts) ranked.push_back(movie);
        // Highest count first, then the smaller name.
        sort(ranked.begin(), ranked.end(), [&](const string& a, const string& b) {
            int countA = counts[a], countB = counts[b];
            return countA != countB ? countA > countB : a < b;
        });
        if ((int)ranked.size() > k) ranked.resize(k);
        return ranked;
    }
};

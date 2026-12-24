#include <algorithm>
#include <climits>
#include <cstdlib>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class WordDistance {
    unordered_map<string, vector<int>> positions;

public:
    WordDistance(vector<string>& words) {
        for (int i = 0; i < (int)words.size(); i++) positions[words[i]].push_back(i);
    }

    int shortest(string word1, string word2) {
        const vector<int>& places1 = positions[word1];
        const vector<int>& places2 = positions[word2];
        int best = INT_MAX, i = 0, j = 0;
        while (i < (int)places1.size() && j < (int)places2.size()) {
            int place1 = places1[i], place2 = places2[j];
            int gap = abs(place1 - place2);
            best = min(best, gap);
            // The earlier place is finished: later places of the other word are only farther from it.
            if (place1 < place2) i++; else j++;
        }
        return best;
    }
};

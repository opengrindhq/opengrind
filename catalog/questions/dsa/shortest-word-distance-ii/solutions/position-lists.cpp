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
        const vector<int>& a = positions[word1];
        const vector<int>& b = positions[word2];
        int best = INT_MAX, i = 0, j = 0;
        while (i < (int)a.size() && j < (int)b.size()) {
            best = min(best, abs(a[i] - b[j]));
            if (a[i] < b[j]) i++; else j++;
        }
        return best;
    }
};

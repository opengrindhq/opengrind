#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
    void choose(vector<int>& values, int i, int half, vector<int>& kept, vector<vector<int>>& ways) {
        if ((int)kept.size() == half) {
            ways.push_back(kept);
            return;
        }
        if (i == (int)values.size()) return;
        kept.push_back(values[i]);
        choose(values, i + 1, half, kept, ways);
        kept.pop_back();
        choose(values, i + 1, half, kept, ways);
    }

public:
    int largestSetSize(vector<int>& first, vector<int>& second) {
        int half = first.size() / 2;
        // Every way to choose which half of each list stays.
        vector<vector<int>> firstWays, secondWays;
        vector<int> building;
        choose(first, 0, half, building, firstWays);
        choose(second, 0, half, building, secondWays);
        int best = 0;
        for (auto& kept : firstWays) {
            for (auto& other : secondWays) {
                unordered_set<int> together(kept.begin(), kept.end());
                together.insert(other.begin(), other.end());
                best = max(best, (int)together.size());
            }
        }
        return best;
    }
};
